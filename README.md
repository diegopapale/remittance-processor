# Remittance Processor

## 📌 Visão Geral

Este projeto implementa um sistema de processamento de arquivos de remessa (.rem), com foco em escalabilidade, resiliência e desacoplamento, utilizando arquitetura orientada a eventos.

A aplicação recebe arquivos contendo registros de cobrança, aplica regras de negócio, persiste os dados e realiza integração com uma API externa, garantindo rastreabilidade e consistência dos dados.

---

## 🧱 Arquitetura

A solução foi construída utilizando uma arquitetura orientada a eventos (Event-Driven Architecture), com separação clara de responsabilidades entre camadas.

### Componentes principais:

* API de entrada (Minimal API)
* Worker de processamento
* Worker de integração externa
* Mensageria com RabbitMQ
* Banco de dados PostgreSQL
* Observabilidade com logs estruturados

### Fluxo de processamento:

1. A API recebe um arquivo `.rem`
2. O conteúdo é publicado na fila `file-processing`
3. O Worker consome a fila e processa os dados
4. Regras de negócio são aplicadas:

   * Validação de valor máximo
   * Validação de CNPJ
   * Regra de limite de 30% por pagador
5. Os dados válidos são persistidos
6. Os pagamentos são enviados para a fila `payment-integration`
7. Um segundo Worker envia os pagamentos para a API externa
8. O retorno é tratado via webhook

---

## 🧩 Estrutura do Projeto

```
/src
 ├── RemittanceProcessor.Api
 ├── RemittanceProcessor.Worker
 ├── RemittanceProcessor.Application
 ├── RemittanceProcessor.Domain
 └── RemittanceProcessor.Infrastructure

/scripts
 └── init.sql
```

---

## ⚙️ Tecnologias Utilizadas

* .NET 8 (Minimal API + Worker Service)
* PostgreSQL
* RabbitMQ
* Dapper
* Polly (Retry)
* Serilog (Logs estruturados)

---

## 🧠 Decisões Técnicas

### Arquitetura

Foi adotada uma arquitetura orientada a eventos para garantir desacoplamento entre os componentes e permitir escalabilidade horizontal.

### Persistência

O PostgreSQL foi escolhido por ser robusto, open-source e eficiente em cenários de alta concorrência.

### Mensageria

O RabbitMQ foi utilizado para comunicação assíncrona entre os serviços, evitando processamento síncrono e melhorando a resiliência.

### Resiliência

Foi implementado retry com backoff exponencial utilizando Polly para chamadas externas.

### Observabilidade

Logs estruturados foram implementados com Serilog, permitindo integração com ferramentas como Datadog.

---

## 📊 Modelagem de Dados

O modelo inclui as seguintes entidades principais:

* `files`: controle de arquivos recebidos
* `payments`: registros de pagamentos processados
* `payment_status_history`: histórico de status

Os scripts de criação do banco estão disponíveis em:

```
/scripts/init.sql
```

---

## 🔐 Regras de Negócio

* Valor máximo por item: R$ 10.000,00
* CNPJ deve ser válido
* O total por pagador no dia não pode ultrapassar 30% do total do arquivo
* Processamento assíncrono com envio para API externa
* Retorno via webhook

---

## 🚀 Como Executar o Projeto

### Pré-requisitos

* .NET 8 SDK
* PostgreSQL
* RabbitMQ

---

### 1. Subir dependências (RabbitMQ)

Via Docker:

```
docker run -d --hostname rabbitmq \
  -p 5672:5672 -p 15672:15672 \
  rabbitmq:3-management
```

Painel:
http://localhost:15672
Usuário: guest / guest

---

### 2. Criar banco de dados

Criar o banco:

```
remittance_db
```

Executar o script:

```
/scripts/init.sql
```

---

### 3. Configurar connection string

No `appsettings.json`:

```
Host=localhost;Port=5432;Database=remittance_db;Username=postgres;Password=postgres
```

---

### 4. Executar aplicação

Rodar API:

```
dotnet run --project RemittanceProcessor.Api
```

Rodar Worker:

```
dotnet run --project RemittanceProcessor.Worker
```

---

### 5. Testar envio de arquivo

Endpoint:

```
POST /upload
```

Enviar arquivo `.rem` com conteúdo:

```
CNPJ;EMAIL;VALOR;CODIGO;PARCELA;DATA_VENCIMENTO
12345678000199;teste@email.com;5000;ABC123;1;2026-04-10
```

---

## 🔄 Webhook

Endpoint disponível:

```
POST /webhook
```

Responsável por atualizar o status dos pagamentos com base no retorno da API externa.

---

## 📈 Diferenciais Implementados

* Arquitetura orientada a eventos
* Processamento assíncrono
* Retry com backoff exponencial
* Logs estruturados
* Separação por camadas (DDD simplificado)
* Índices otimizados no banco
* Preparado para escalabilidade horizontal

---

## 🧠 Considerações Finais

A solução foi projetada visando equilíbrio entre performance, custo e segurança, garantindo processamento contínuo e confiável dos dados.

A arquitetura permite evolução futura com baixo acoplamento, incluindo melhorias como:

* Outbox Pattern
* Dead Letter Queue
* Circuit Breaker
* Monitoramento avançado

---
