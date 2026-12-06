<!-- spectro-managed: true -->
# Esclarecimentos: Valor total na lista de pedidos

## CL-001 — Composição do valor total

- Severidade: Blocking (resolvida)
- Pergunta: Na coluna `Valor total do pedido`, deve ser exibido o total bruto dos itens antes do desconto ou o total líquido após subtrair o desconto registrado?
- Decisão: Exibir o total líquido: soma de quantidade vezes preço unitário de todos os itens menos o desconto monetário registrado no pedido; considerar desconto zero quando não houver desconto.
- Evidência: A especificação existente do detalhe do pedido distingue `Total estimado` (soma de quantidade × preço unitário) e `Total após o desconto` (total estimado menos desconto), mas não estabelece qual desses valores deve ser usado na tabela geral.
- Requisitos afetados: `FR-002`, `AC-002`, `AC-004`.
- Data: 2026-12-06
