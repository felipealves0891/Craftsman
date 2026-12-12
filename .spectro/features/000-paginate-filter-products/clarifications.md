<!-- spectro-managed: true -->
# Clarificações: Paginação e filtros na lista de produtos

| ID | Dúvida | Classificação | Impacto | Decisão | Responsável | Data |
|---|---|---|---|---|---|---|
| `Q-001` | Quais status oferecer no filtro e como representar a ausência de filtro? | Major | Define os valores e resultados possíveis do filtro. | Oferecer Ativo, Inativo e Todos. O código define `ProductStatus` somente com `Active` e `Inactive`; não há status ausente a expor. | Agente, com base em `src/Domains/ProductCatalog/Entities/ProductStatus.cs` | 2026-12-12 |
| `Q-002` | O nome deve ser comparado parcial ou exatamente, e como tratar diferenças de caixa e acentos? | Major | Afeta quais produtos correspondem à busca. | Usar correspondência parcial sem distinção entre maiúsculas e minúsculas. Como acentos não foram especificados, assumir comparação sensível a acentos. | Pessoa responsável (regra de caixa); agente (suposição explícita sobre acentos) | 2026-12-12 |
| `Q-003` | Quais opções de quantidade por página e qual valor inicial? | Major | Define as opções disponíveis e o volume inicial da listagem. | Oferecer 5, 10, 25, 50 e 100 itens. Como o valor inicial não foi especificado, assumir 10. | Pessoa responsável (opções); agente (suposição explícita do padrão) | 2026-12-12 |
| `Q-004` | Ao alterar filtro ou quantidade por página, a lista deve voltar à primeira página? | Major | Define a posição de navegação após mudança dos critérios. | Manter a página atual se ainda válida; caso contrário, ajustar para a última página válida. Se não houver resultados, mostrar a página inicial sem itens. | Pessoa responsável | 2026-12-12 |

## Resultado

- Bloqueios restantes: 0.
- Pronto para planejamento: sim. Permanecem duas suposições não bloqueantes: sensibilidade a acentos e tamanho inicial de 10 itens.
