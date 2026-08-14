# Production Incident Challenge

Um sistema funciona no notebook da equipe, mas apresenta lentidão e erros intermitentes quando recebe volume semelhante ao de produção. Seu grupo foi chamado para investigar o incidente.

Este repositório contém problemas intencionais. A meta não é alterar o maior número possível de linhas: é encontrar causas com evidências, corrigir sem quebrar o contrato e comprovar o resultado.

## Tempo sugerido

- Versão curta: 25 minutos, escolhendo as missões 1, 2 e 4.
- Workshop completo: 45 a 60 minutos.

## Pré-requisito

Somente Docker Desktop com Docker Compose. Não é necessário instalar .NET nem SQL Server.

## Iniciar o ambiente

Na raiz deste projeto:

```powershell
docker compose up --build
```

Na primeira execução, aguarde a mensagem de que a API está escutando na porta 8080 dentro do container. O processo cria automaticamente:

- 10.000 clientes;
- 500.000 pedidos;
- índice inicial da aplicação;
- API e documentação Swagger.

Acesse:

- Swagger: http://localhost:5100/swagger
- Liveness: http://localhost:5100/health/live
- Readiness: http://localhost:5100/health/ready
- Métricas locais: http://localhost:5100/api/diagnostics/metrics

Para validar a instalação:

```powershell
./scripts/smoke-test.ps1
```

Para apagar a massa e começar novamente:

```powershell
./scripts/reset.ps1
```

A senha do Compose é exclusivamente local e didática. Ela não deve ser reutilizada em nenhum outro ambiente.

## Publicar como outro repositório

Esta pasta é um projeto independente. Depois de criar um repositório vazio no GitHub, execute dentro de `production-challenge`:

```powershell
git add .
git commit -m "Create production incident challenge"
git remote add origin https://github.com/SEU-USUARIO/production-incident-challenge.git
git push -u origin main
```

Não copie `../CHALLENGE-FACILITATOR-PRIVATE.md`: esse arquivo contém o gabarito e foi mantido fora do projeto de propósito.

## O incidente

Às 14h, o suporte registrou reclamações de busca lenta, navegação degradada no histórico de pedidos, relatório consumindo muitos recursos e checkout falhando de forma intermitente.

O painel mostrou:

```text
P95 acima do esperado
Taxa de erros crescente no checkout
CPU e leitura elevadas no SQL Server
Consumo de memória elevado durante o relatório
```

A equipe informou apenas: “na nossa máquina estava rápido”.

## Contrato que deve ser preservado

- As rotas existentes devem continuar funcionando.
- O JSON não pode perder campos já existentes.
- Os resultados funcionais devem permanecer iguais.
- Os limites de parâmetros devem continuar protegendo o ambiente.
- Uma otimização precisa ser acompanhada por evidência antes/depois.

## Missões e pontos

### 1. Busca de pedidos — 2 pontos

```http
GET /api/incidents/orders/search?customerId=4589
```

- Identifique por que a busca avalia mais dados do que deveria: 1 ponto.
- Implemente e meça uma correção preservando o resultado: 1 ponto.

### 2. Página profunda — 2 pontos

```http
GET /api/incidents/orders?page=8000&pageSize=50
```

- Explique por que retornar 50 registros pode continuar caro: 1 ponto.
- Implemente uma estratégia escalável sem remover a rota atual: 1 ponto.

### 3. Relatório por status — 2 pontos

```http
GET /api/incidents/reports/status-summary?take=250000
```

- Demonstre onde estão ocorrendo transferência e processamento desnecessários: 1 ponto.
- Reduza o trabalho da aplicação mantendo os mesmos totais: 1 ponto.

### 4. Checkout intermitente — 2 pontos

Execute várias vezes:

```http
POST /api/incidents/checkout?mode=slow
POST /api/incidents/checkout?mode=error
```

- Use o Trace ID para identificar etapas lentas ou com erro: 1 ponto.
- Explique por que algumas etapas desaparecem depois de uma falha: 1 ponto.

### 5. Log investigável — 2 pontos

```http
POST /api/incidents/logs/payment-failure
```

- Liste os contextos ausentes no log atual: 1 ponto.
- Produza um log estruturado e correlacionável, sem registrar dados sensíveis: 1 ponto.

### Bônus — até 2 pontos

- Teste automatizado que protege uma correção: 1 ponto.
- Comparação de carga com P95 e taxa de erro antes/depois: 1 ponto.

Pontuação máxima: **12 pontos**.

## Como investigar

Você pode usar:

- Swagger e cabeçalho `X-Trace-Id`;
- console da API com os spans do checkout;
- endpoint de métricas;
- código-fonte e logs do Entity Framework;
- plano de execução, `STATISTICS IO` e `STATISTICS TIME`;
- teste de carga incluído no projeto.

Exemplo de carga:

```powershell
docker run --rm -i grafana/k6 run -e BASE_URL=http://host.docker.internal:5100 -e TARGET=search - < loadtest/k6.js
```

Alvos disponíveis: `search`, `pagination`, `report` e `checkout`.

## Entrega

Crie uma branch e envie um Pull Request contendo as correções e o arquivo `INCIDENT-REPORT.md` preenchido a partir de [SUBMISSION_TEMPLATE.md](SUBMISSION_TEMPLATE.md).

Não vale responder somente “aumentar CPU”, “aumentar timeout” ou “adicionar cache”. Cada conclusão precisa indicar a evidência que levou até ela.

## Critério principal

> Em produção, a melhor correção não é a mais rápida de escrever. É aquela cuja causa e resultado podem ser demonstrados.
