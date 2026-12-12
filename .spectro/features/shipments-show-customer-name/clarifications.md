<!-- spectro-managed: true -->
# Clarificações: Exibir cliente na lista de envios

| ID | Dúvida | Classificação | Impacto | Decisão | Responsável | Data |
|---|---|---|---|---|---|---|
| `Q-001` | Como apresentar a coluna quando o pedido não possuir cliente ou o nome estiver vazio? | Minor | Evita célula sem identificação visual e mantém consistência com a listagem de pedidos. | Exibir `-`, seguindo o tratamento já usado em `src/App/Views/Orders/Index.cshtml` para `CustomerName` ausente. | Agente, com base no padrão existente | 2026-12-08 |

## Resultado

- Bloqueios restantes: 0
- Pronto para planejamento: sim
