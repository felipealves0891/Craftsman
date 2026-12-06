<!-- spectro-managed: true -->
# Plano: Valor total na lista de pedidos

## Contexto e objetivo técnico

A rota `OrdersController.Index` obtém a lista por `OrderQueryService.ListAsync`. O serviço atualmente transforma cada `Order` em `OrderListItemViewModel`, incluindo o desconto, a quantidade de itens e demais dados de listagem. `Views/Orders/Index.cshtml` converte esse modelo para `OrdersIndexPage.OrderRow`; `OrdersIndexPage.razor` renderiza a coluna `Desconto`. O total líquido solicitado não está disponível diretamente no modelo atual, mas os itens da entidade possuem quantidade e preço unitário e o pedido possui desconto monetário.

O objetivo é calcular o valor líquido a partir dos dados já carregados para a listagem e substituir apenas a coluna de desconto na tabela geral.

## Solução proposta

- Trocar o campo de desconto do modelo de listagem por um valor decimal de total líquido (ou adicionar o novo valor e remover o campo antigo caso usos internos exijam transição localizada; não manter dados sem consumidor).
- Em `OrderQueryService.ListAsync`, calcular por pedido a soma de `Quantity × UnitPrice.Amount` e subtrair `Discount.Amount.Amount`, usando zero quando não houver desconto.
- Encaminhar o valor pelo modelo e pela view Razor para `OrdersIndexPage.OrderRow`; formatar na view conforme o padrão monetário já usado pela interface (`ToString("C")`).
- Substituir o cabeçalho e célula `Desconto` por `Valor total do pedido`; manter as demais colunas, estado vazio e ações sem alteração.
- Não alterar domínio, persistência, criação/edição, liquidação financeira, autorização ou dependências.

## Arquitetura e contratos

- Fluxo: `OrderRepository.ListAsync` → domínio `Order` e itens → `OrderQueryService.ListAsync` → `OrderListItemViewModel` → `Views/Orders/Index.cshtml` → `OrdersIndexPage.OrderRow` → tabela.
- Contrato interno afetado: modelo de listagem e record de linha do componente Razor. Atualizar todos os construtores/usos localizados e testes correspondentes.
- Fórmula: `Σ(item.Quantity × item.UnitPrice.Amount) − (order.Discount?.Amount.Amount ?? 0)`. Não limitar o resultado a zero; o esclarecimento determina subtração direta e não estabelece piso.
- O fluxo é somente leitura. Não há migração, escrita, mudança concorrente, novo endpoint, nova autorização ou observabilidade necessária.
- Formatação: reutilizar `ToString("C")` no ponto de apresentação existente. Não introduzir conversão cambial nem regra nova de moeda.

## Alternativas consideradas

- Calcular a soma na view: não escolhido, pois a view recebe um modelo resumido e não deve reconstruir dados do domínio; além disso, moveria composição de dados para apresentação.
- Persistir um total ou ampliar o esquema: fora de escopo e redundante, pois itens e desconto já fornecem os componentes necessários.
- Reutilizar o total do detalhe: o detalhe calcula estimativas a partir de seus próprios dados e não é fonte para a lista; o serviço de listagem já possui as entidades necessárias.

## Riscos e compatibilidade

- A alteração do record de listagem/linha pode exigir atualização de construtores em testes e pontos de apresentação.
- O cálculo assume que a soma de itens e o desconto usam a moeda coerente já adotada pelos pedidos; não há conversão monetária solicitada.
- Um desconto maior que o total dos itens pode resultar em valor negativo por subtração direta. Não foi solicitada regra de truncamento.
- A listagem já carrega entidades com seus itens para contar `ItemCount`; o cálculo utiliza esses mesmos dados, sem consulta adicional planejada.
- Segurança: mudança de apresentação em fluxo de leitura existente; sem nova entrada, permissão ou dado persistido.

## Estratégia de testes

- Teste de serviço para total com múltiplos itens e desconto, confirmando a soma quantidade × preço e a subtração do desconto.
- Teste de serviço para pedido sem desconto, confirmando que o valor líquido equivale à soma dos itens.
- Teste de renderização do componente para o novo rótulo e valor monetário e ausência da coluna antiga.
- Verificar que as demais informações/ações e a tabela vazia continuam renderizadas.
- Associar validações aos critérios de aceite na tabela de rastreabilidade e executar os gates configurados em `.spectro/config.yaml` durante a implementação. Nenhum teste ou gate foi executado no planejamento.

## Rastreabilidade

| Requisito | Critério de aceite | Tarefa |
|---|---|---|
| `FR-001` | `AC-001` | `TASK-002` |
| `FR-002`, `NFR-001` | `AC-002`, `AC-004` | `TASK-001`, `TASK-002` |
| `CON-001`, `CON-002` | `AC-003` | `TASK-002` |
