<!-- spectro-managed: true -->
# Clarificações: Consolidar a interface no App

| ID | Dúvida | Classificação | Impacto | Decisão e justificativa | Responsável | Data |
|---|---|---|---|---|---|---|
| `Q-001` | Qual versão do .NET serve de referência diante da divergência com a constituição? | Major | `CON-002`, `FR-002`, `AC-003` | Preservar `net10.0` e as imagens .NET 10. Todos os `.csproj` e as imagens de build e runtime do Dockerfile confirmam a versão em uso. O ajuste global da constituição fica fora desta feature. | Agente, com base no repositório | 2026-12-06 |
| `Q-002` | O que deve ser preservado quando componentes e arquivos estáticos mudarem de projeto? | Major | `FR-001`, `NFR-001`, `AC-001`, `AC-005` | Transferir os arquivos versionados de interface e preservar as rotas e o comportamento das telas, incluindo submissões válidas, rejeições e mensagens existentes. Referências internas a tipos e recursos podem ser ajustadas para o App. A evidência disponível são as views consumidoras, a configuração de arquivos estáticos em `Program.cs` e as ações MVC protegidas por antiforgery. | Agente, com base no escopo e no repositório | 2026-12-06 |
| `Q-003` | Quais consumidores entram na remoção do projeto? | Major | `FR-002`, `FR-003`, `AC-002` a `AC-004` | Atualizar a solução, as referências de projeto, os testes afetados, o Dockerfile e a documentação operacional vigente. Esses consumidores foram localizados na busca por `Craftsman.UI` e `src/UI`. O fluxo Docker de restore e publicação faz parte do aceite. | Agente, com base no repositório | 2026-12-06 |
| `Q-004` | A consolidação exige novos contratos de dados, concorrência ou desempenho? | Minor | `FR-001`, `NFR-001` | Aplicar os contratos e limites vigentes aos fluxos afetados, inclusive validação, persistência e tratamento de concorrência. A solicitação muda a localização do código da interface e não estabelece carga, limites ou metas quantitativas novas. | Agente, com base no escopo solicitado | 2026-12-06 |

## Resultado

- Bloqueios restantes: 0.
- Questões abertas: 0 Major e 0 Minor.
- Pronto para planejamento: sim.
