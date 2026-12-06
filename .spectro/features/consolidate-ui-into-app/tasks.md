<!-- spectro-managed: true -->
# Tarefas: Consolidar a interface no App

| ID | Tarefa | Requisito | Critério de aceite | Dependências | Status |
|---|---|---|---|---|---|
| `TASK-001` | Transferir componentes, imports, tipos auxiliares e recursos estáticos para o App e ajustar seus consumidores | `FR-001`, `FR-002`, `NFR-001`, `CON-001` | `AC-001`, `AC-002`, `AC-005` | — | completed |
| `TASK-002` | Remover o projeto UI e atualizar solução, Dockerfile e documentação operacional | `FR-002`, `FR-003`, `CON-001`, `CON-002` | `AC-002`, `AC-003`, `AC-004` | `TASK-001` | completed |
| `TASK-003` | Verificar regressões de renderização, autorização e antiforgery | `FR-001`, `NFR-001`, `NFR-002` | `AC-001`, `AC-002`, `AC-005` | `TASK-002` | completed |
| `TASK-004` | Executar gates e validar execução local e publicação em contêiner | `FR-001`, `FR-002`, `NFR-002`, `CON-002` | `AC-001`, `AC-002`, `AC-003` | `TASK-003` | blocked |

## Critérios de conclusão por tarefa

### TASK-001 — Transferir a interface

- Componentes afetados incluem `src/UI/Components`, `_Imports.razor`, `wwwroot`, `src/App/Components`, `src/App/Views` e os testes que importam os namespaces transferidos.
- A transferência está completa quando cada arquivo versionado da interface tem destino no App e os consumidores apontam para `Craftsman.Components.*`. Conferir parâmetros Razor, URLs de ações e campos dos formulários no diff. Aplicar `TASK-001` e `TASK-002` no mesmo incremento compilável e executar os testes de componentes após a retirada da referência antiga.
- Risco principal é divergência de namespaces ou do escopo dos imports Razor.

### TASK-002 — Remover o projeto e atualizar consumidores operacionais

- Componentes afetados incluem `Craftsman.UI.csproj`, `Craftsman.slnx`, `src/App/Craftsman.csproj`, `Dockerfile` e `docs/manual_orders.md`.
- Concluir quando o projeto e suas referências operacionais forem removidos, os caminhos da documentação apontarem para os arquivos no App e `net10.0` e as imagens Docker vigentes estiverem preservados. Verificar com busca textual, restore e build da solução. O teste da imagem ocorre em `TASK-004`.
- Risco principal é uma referência residual quebrar o restore a partir de checkout limpo.

### TASK-003 — Verificar a regressão funcional e de segurança

- Usar os testes de componentes em `tests/Craftsman.Tests/Application` e `tests/Craftsman.Tests/Production`, além da infraestrutura em `tests/Craftsman.Tests/Integration/Http`.
- Concluir com evidência de renderização e de submissão válida para fluxo representativo, além de rejeição por permissão insuficiente e por antiforgery ausente ou inválido sem mutação de dados. Reutilizar a cobertura existente e complementar lacunas nas operações afetadas.
- Risco principal é uma view compilar e ainda assim omitir campos de formulário ou dados de renderização necessários em execução.

### TASK-004 — Validar build, testes e publicação

- Usar os gates de `.spectro/config.yaml`, a solução e o Dockerfile. Registrar restore, build, testes, dependências e cobertura. Comparar os resultados de cobertura com a constituição e registrar a revisão de segurança do diff e as limitações encontradas.
- Concluir quando houver evidência de execução local, artefato publicado com os arquivos transferidos e resposta HTTP da imagem iniciada por uma rota que use um componente transferido. Verificar o carregamento dos recursos usados pelas telas.
- Riscos principais são divergência entre build local e publicação, requisitos de ambiente do contêiner e diferenças entre os limiares de cobertura registrados no projeto.

## Regras de execução

- Aplicar os cortes de escopo da especificação e usar o fluxo MVC e Razor atual. Preservar os contratos de renderização, as proteções das operações e os limites existentes.
- Registrar as evidências de validação no fluxo Spectro. O workflow prevê aprovação humana nas etapas de plano e conclusão.

## Progresso

- Concluídas: `TASK-001`, `TASK-002` e `TASK-003`.
- Bloqueadas por ambiguidade: nenhuma.
- Aprovação do plano: concedida pelo solicitante em 2026-12-06.

## Evidências da implementação

- `TASK-001` e `TASK-002` moveram os arquivos versionados de interface para o App, removeram `src/UI` da solução e da compilação, e atualizaram imports, documentação e referências diretas e compostas nos testes.
- `TASK-003` foi verificada pela suíte existente, incluindo os testes HTTP de pedidos e produção para renderização, mutação autorizada e rejeição por permissão insuficiente ou ausência de antiforgery. A reexecução após ajustar os caminhos dos testes aprovou 433 testes.
- `TASK-004` registrou restore e build com zero avisos e zero erros. A consulta NuGet de dependências diretas e transitivas não apontou pacotes vulneráveis. A imagem Docker .NET 10 iniciou com PostgreSQL descartável e respondeu HTTP 200 em `/Account/AccessDenied`, com o conteúdo do componente movido, e em `/background.png`, `/exampleJsInterop.js` e `/css/site.css`.
- A coleta Cobertura mediu 88,68% de linhas e 74,18% de branches globais. Os valores superam 85% e 60% do comando configurado e ficam abaixo dos 90% e 75% da constituição. O gate formal e a medição de código alterado permanecem pendentes. O script exige `pwsh` 7 e calcula o diff com base em mudanças commitadas, enquanto a implementação está na árvore de trabalho.
- Revisão de segurança parcial. A inspeção cobriu o transporte de parâmetros e formulários nas views e componentes, o diff de configuração e a busca textual por padrões de segredos. Os testes HTTP existentes e a consulta NuGet complementaram a revisão. Nenhum achado crítico ou alto foi identificado nesse escopo. A busca textual tem alcance limitado e a verificação no contêiner usou uma rota representativa.
