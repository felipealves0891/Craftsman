<!-- spectro-managed: true -->
# Clarificações — Endereço do cliente

| ID | Dúvida | Classificação | Requisitos afetados | Decisão e justificativa | Responsável | Data |
|---|---|---|---|---|---|---|
| `Q-001` | Qual é o formato do endereço? | Blocking | `FR-001`, `FR-002` | Um campo de texto livre, conforme a resposta do solicitante. | Solicitante | 2026-12-06 |
| `Q-002` | O campo é obrigatório? | Blocking | `FR-001`, `FR-002`, `NFR-001` | O endereço é opcional. A ausência é válida para clientes novos e existentes. | Solicitante | 2026-12-06 |
| `Q-003` | Onde apresentar o endereço? | Blocking | `FR-003`, `NFR-003` | No bloco Cliente da tela de detalhes do pedido. A resposta autoriza a exibição nessa superfície. A ausência de valor é representada pela omissão da linha de endereço. | Solicitante e agente | 2026-12-06 |
| `Q-004` | Qual identidade vincula o endereço ao cliente no pedido manual? | Major | `FR-001`, `NFR-001`, `CON-002` | Vincular ao identificador do cliente e preservar a resolução por nome normalizado. O serviço de pedido manual já usa esse critério para encontrar ou criar cadastros. | Evidência do repositório | 2026-12-06 |
| `Q-005` | Como tratar atualizações que omitem o endereço? | Minor | `FR-002` | Preservar o valor gravado como premissa de compatibilidade com o pedido manual atual, que não envia endereço. Uma operação de remoção explícita fica fora dos critérios desta entrega. | Agente | 2026-12-06 |
| `Q-006` | Há um limite de negócio para o texto livre? | Minor | `FR-001` | A resposta confirmou o formato. O limite sugerido de 500 caracteres não foi aprovado e não integra os requisitos de negócio. | Agente | 2026-12-06 |

## Resultado

- Bloqueios restantes — zero.
- Pronto para planejamento — sim.
