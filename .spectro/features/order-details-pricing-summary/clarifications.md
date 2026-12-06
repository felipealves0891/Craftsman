<!-- spectro-managed: true -->
# Esclarecimentos: Resumo de valores no detalhe do pedido

## CL-001 — Composição dos valores do resumo

- Severidade: Major
- Pergunta: Como calcular os três valores do resumo para pedidos já existentes?
- Decisão: `Total estimado` é a soma de quantidade vezes preço unitário de todos os itens do pedido. `Desconto estimado` é o valor monetário registrado em `Order.Discount.Amount`, ou zero quando o pedido não possui desconto. `Total após o desconto` é o total estimado menos o desconto estimado, sem limitar o resultado a zero.
- Justificativa: O resumo do formulário de novo pedido soma quantidade vezes preço unitário, calcula o desconto e exibe a subtração direta (`ManualOrderCreatePage.razor`). A tela de detalhe recebe os itens do pedido, e cada `OrderItem` contém quantidade e preço unitário (`OrderItem.cs`). O desconto é persistido como valor monetário em `OrderDiscount.Amount` e exposto pela consulta do pedido (`OrderDiscount.cs`, `OrderQueryService.cs`). O formulário já permite exibir um total líquido negativo quando o desconto excede o total e apresenta um aviso; portanto, não se introduz uma regra de limite na tela de detalhe.
- Requisitos afetados: `FR-002`, `CON-002`, `AC-002`, `AC-003` e `AC-004`.
- Data: 2026-12-06
