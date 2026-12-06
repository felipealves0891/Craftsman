<!-- spectro-managed: true -->
# Esclarecimentos: Identificadores legíveis na produção do detalhe do pedido

## DEC-001 — Nome do produto e fallback

- **Severidade:** Major
- **Pergunta:** Qual informação do produto deve substituir seu ID na coluna `Produto`, e o que exibir quando essa informação estiver vazia?
- **Decisão:** Exibir o nome do produto. Se o nome estiver vazio, exibir o ID do produto.
- **Justificativa:** Decisão fornecida pelo solicitante em 2026-12-06; resolve a escolha do campo e o fallback sem alterar a identificação usada internamente.
- **Requisitos afetados:** `FR-002`, `AC-002`.
- **Data:** 2026-12-06
