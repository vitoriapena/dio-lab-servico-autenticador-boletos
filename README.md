# DIO Lab: Servico Autenticador de Boletos

Este projeto e um laboratorio basico para fins de demonstracao das capacidades e da arquitetura baseada em eventos utilizando funcoes serverless no Microsoft Azure. Inclui uma interface web para consumo interativo dos endpoints.

## Visao Geral da Arquitetura

```
[Frontend HTML] --> POST /api/barcode-generate --> GerarCodigoBarras --> { barcode, imagemBase64 }
[Frontend HTML] --> POST /api/GeradorBoleto    --> GeradorBoleto    --> Queue: boletos-queue
[Frontend HTML] --> POST /api/ValidarBoleto    --> ValidarBoleto    --> { valido: true/false }
                                                      Queue: boletos-queue --> SalvarBoleto --> Cosmos DB
```

## Stack e Infraestrutura

| Componente | Tecnologia |
|---|---|
| Linguagem | C# (.NET 9) |
| Modelo de execucao | Azure Functions v4 (Isolated Worker) |
| Geracao de barcode | ZXing.Net + SkiaSharp (Code128, PNG Base64) |
| Mensageria assincrona | Azure Storage Queues |
| Persistencia NoSQL | Azure Cosmos DB |
| Frontend | HTML + CSS + JavaScript (vanilla) |

## Estrutura do Projeto

```
/
  GeradorBoleto.cs          # Funcao HTTP: gera boleto e envia para a fila
  ValidarBoleto.cs          # Funcao HTTP: valida o codigo de barras
  GerarCodigoBarras.cs      # Funcao HTTP: gera codigo + imagem Base64
  SalvarBoleto.cs           # Funcao Queue: consome fila e persiste no Cosmos DB
  Program.cs                # Entry point do Isolated Worker
  host.json                 # Configuracoes do runtime do Functions
  local.settings.json       # Variaveis de ambiente para desenvolvimento local
  Models/
    Boleto.cs               # Entidade principal
    BarcodeModels.cs        # Request e Response do endpoint barcode-generate
  Services/
    BarcodeService.cs       # Logica de geracao de codigo e imagem de barcode
  wwwroot/
    index.html              # Estrutura HTML da interface web
    style.css               # Estilos e design system (dark mode, componentes)
    app.js                  # Logica de chamadas a API (fetch, tabs, helpers)
```

## Funcoes e Contratos de API

### POST /api/barcode-generate

Gera um codigo de barras de 47 digitos no padrao bancario simulado e retorna a imagem em Base64.

Request:
```json
{
  "dataVencimento": "2025-04-10",
  "valor": 102
}
```

Response:
```json
{
  "barcode": "341920250410000010200123456",
  "imagemBase64": "iVBORw0KGgo..."
}
```

### POST /api/GeradorBoleto

Registra um boleto e despacha para processamento assincrono via fila.

Request:
```json
{
  "pagador": "Joao Silva",
  "valor": 150.00,
  "dataVencimento": "2025-05-01"
}
```

Response:
```json
{
  "mensagem": "Boleto enviado para processamento",
  "boleto": { "id": "...", "codigoBarras": "...", ... }
}
```

### POST /api/ValidarBoleto

Valida o layout de um codigo de barras segundo a regra do laboratorio (deve iniciar com "341").

Request:
```json
{
  "codigoBarras": "3419202504100000102..."
}
```

Response:
```json
{
  "codigoBarras": "3419...",
  "valido": true,
  "mensagem": "Boleto validado com sucesso."
}
```

## Execucao e Testes Locais

1. Instale os pre-requisitos:
   - .NET 9 SDK
   - Azure Functions Core Tools v4 (`npm install -g azure-functions-core-tools@4`)
   - Azurite (emulador de Storage local): `npm install -g azurite`

2. Configure o `local.settings.json`:
   - `AzureWebJobsStorage`: Use `UseDevelopmentStorage=true` com o Azurite rodando.
   - `CosmosDBConnection`: Endpoint e chave do emulador local do Cosmos DB.

3. Inicie o projeto:
   ```bash
   func start
   ```

4. Abra o arquivo `wwwroot/index.html` diretamente no navegador para usar a interface web interativa apontada para `http://localhost:7073`.
