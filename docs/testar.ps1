# Teste manual do Marketplace C (PowerShell 5.1).
# Requer a API Development em http://localhost:5295. Cria anúncios de teste;
# encerra os que criar, mas não apaga os registros do banco.

$base = 'http://localhost:5295/api/anuncios'
$doacao = 'DOA' + [char]0x00C7 + [char]0x00C3 + 'O'
$script:falhas = 0

function Chamar($metodo, $url, $obj = $null) {
    $p = @{ Method = $metodo; Uri = $url; UseBasicParsing = $true; TimeoutSec = 10 }
    if ($null -ne $obj) {
        $p.ContentType = 'application/json; charset=utf-8'
        $p.Body = [Text.Encoding]::UTF8.GetBytes(($obj | ConvertTo-Json -Depth 5 -Compress))
    }
    try {
        $r = Invoke-WebRequest @p
        return [pscustomobject]@{ Status = [int]$r.StatusCode; Corpo = $r.Content }
    }
    catch {
        $st = 0
        if ($_.Exception.Response) {
            $st = [int]$_.Exception.Response.StatusCode
        }
        $c = $_.ErrorDetails.Message
        if (-not $c -and $_.Exception.Response) {
            try {
                $reader = New-Object IO.StreamReader($_.Exception.Response.GetResponseStream())
                $c = $reader.ReadToEnd()
                $reader.Dispose()
            } catch {}
        }
        return [pscustomobject]@{ Status = $st; Corpo = $c }
    }
}

function Ver($nome, $esperado, $obtido, $detalhe = '') {
    if ($obtido -eq $esperado) { $resultado = 'OK' } else { $resultado = 'FALHA'; $script:falhas++ }
    '{0,-38} esperado {1}  obtido {2}  {3} {4}' -f $nome, $esperado, $obtido, $resultado, $detalhe
}

function Novo($lote, $preco, $modalidade) {
    return @{
        idLote = $lote
        titulo = 'Teste automatizado Marketplace'
        descricao = 'Anúncio criado pelo script testar.ps1'
        quantidadeOfertada = 1
        preco = $preco
        dataExpiracao = $null
        modalidade = $modalidade
    }
}

function TemAnuncio($json, $id) {
    if (-not $json) { return $false }
    try {
        $itens = @($json | ConvertFrom-Json)
        return [bool]($itens | Where-Object { $_.idAnuncio -eq $id } | Select-Object -First 1)
    } catch {
        return $false
    }
}

function ResumoCorpo($corpo) {
    if (-not $corpo) { return '' }
    try {
        $json = $corpo | ConvertFrom-Json
        $texto = if ($json.detail) { $json.detail } elseif ($json.title) { $json.title } else { $null }
        if ($texto) { return ([string]$texto).Trim() }
    } catch {}
    $texto = ([string]$corpo -replace '\s+', ' ').Trim()
    if ($texto.Length -gt 120) { $texto = $texto.Substring(0, 117) + '...' }
    return $texto
}

# Pré-requisito: sem lista pública, não cria registros de teste.
$listaInicial = Chamar GET $base
if ($listaInicial.Status -eq 200) {
    Ver 'GET lista pública' 200 $listaInicial.Status
} else {
    Ver 'GET lista pública' 200 $listaInicial.Status (ResumoCorpo $listaInicial.Corpo)
}
if ($listaInicial.Status -ne 200) {
    'Testes interrompidos: a API não respondeu 200 em GET /api/anuncios.'
    return
}

# Para no primeiro lote que aceita publicação, evitando anúncios extras.
$criado = $null
$loteOk = $null
$lote400 = $null
$lote403 = $null
$lote404 = $null
foreach ($id in 1..16) {
    $r = Chamar POST $base (Novo $id 10 'VENDA')
    $resumo = if ($r.Status -eq 201) { 'anúncio criado' } else { ResumoCorpo $r.Corpo }
    "lote $id -> HTTP $($r.Status) $resumo"
    if ($r.Status -eq 201) {
        $criado = $r.Corpo | ConvertFrom-Json
        $loteOk = $id
        break
    }
    if ($r.Status -eq 400 -and -not $lote400) { $lote400 = $id }
    if ($r.Status -eq 403 -and -not $lote403) { $lote403 = $id }
    if ($r.Status -eq 404 -and -not $lote404) { $lote404 = $id }
}

if (-not $criado) {
    "Nenhum lote entre 1 e 16 aceitou publicação. Observados: 400=$lote400; 403=$lote403; 404=$lote404."
    'Testes restantes interrompidos; nenhum anúncio de teste foi criado.'
    return
}

$aid = [int]$criado.idAnuncio
"Anúncio de teste: $aid (lote $loteOk). Observados antes do primeiro 201: 400=$lote400; 403=$lote403; 404=$lote404."

$completo = $criado.empresa -and $criado.residuo -and $criado.lote -and
    ($null -ne $criado.quantidadeDisponivel) -and ($criado.PSObject.Properties.Name -contains 'imagemUrl')
Ver 'POST cria e devolve dados completos' 201 $([int]$(if ($completo) { 201 } else { 0 }))

$lista = Chamar GET $base
Ver 'GET lista contém o anúncio' 200 $([int]$(if (TemAnuncio $lista.Corpo $aid) { 200 } else { 0 }))

Ver 'GET detalhe' 200 (Chamar GET "$base/$aid").Status
Ver 'GET inexistente' 404 (Chamar GET "$base/999999").Status
Ver 'PATCH PAUSADO' 204 (Chamar PATCH "$base/$aid/status" @{ status = 'PAUSADO' }).Status

$listaPausada = Chamar GET $base
Ver 'Anúncio pausado some da lista pública' 200 $([int]$(if (-not (TemAnuncio $listaPausada.Corpo $aid)) { 200 } else { 0 }))
$meus = Chamar GET "$base/meus"
Ver 'GET /meus inclui anúncio pausado' 200 $([int]$(if (TemAnuncio $meus.Corpo $aid) { 200 } else { 0 }))

Ver 'PATCH ATIVO' 204 (Chamar PATCH "$base/$aid/status" @{ status = 'ATIVO' }).Status
Ver 'PATCH ENCERRADO' 204 (Chamar PATCH "$base/$aid/status" @{ status = 'ENCERRADO' }).Status
Ver 'ENCERRADO não reativa' 400 (Chamar PATCH "$base/$aid/status" @{ status = 'ATIVO' }).Status

Ver 'VENDA com preço zero' 400 (Chamar POST $base (Novo $loteOk 0 'VENDA')).Status

$doacaoResultado = Chamar POST $base (Novo $loteOk 50 $doacao)
$precoDoacao = $null
if ($doacaoResultado.Status -eq 201) {
    $doacaoAnuncio = $doacaoResultado.Corpo | ConvertFrom-Json
    $precoDoacao = $doacaoAnuncio.preco
}
$doacaoOk = ($doacaoResultado.Status -eq 201 -and $precoDoacao -eq 0)
Ver 'DOAÇÃO cria com preço zero' 1 ([int]$doacaoOk) "HTTP $($doacaoResultado.Status); preço devolvido=$precoDoacao"

# Deixa os anúncios de teste encerrados para não aparecerem no catálogo.
if ($doacaoResultado.Status -eq 201) {
    $doacaoId = [int]$doacaoAnuncio.idAnuncio
    Ver 'Encerrar anúncio de doação de teste' 204 (Chamar PATCH "$base/$doacaoId/status" @{ status = 'ENCERRADO' }).Status
}

"IDs observados: lote publicado=$loteOk; lote 400=$lote400; lote 403=$lote403; lote 404=$lote404; anúncio=$aid"
"Falhas: $script:falhas"
