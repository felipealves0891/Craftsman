<!-- spectro-managed: true -->
# Revisão: Identificadores legíveis na produção do detalhe do pedido

- **Review ID:** `review-20261206T233500Z`
- **Decisão:** `approved`
- **HEAD revisado:** `3c4dc6dfa7148036b3057e2e824fd8bdb5c93402`
- **Base do diff:** `develop`
- **Validade dos gates:** `gates.json` registra `code_revision` `2048617937206dc9187f1058bdb73222d484b639`. A comparação entre esse commit e o HEAD atual contém somente `gates.json` e `state.json`; o código e os artefatos de requisito/tarefas são os mesmos avaliados pelos gates.
- **Rastreabilidade:** `validate_traceability.ps1` retornou `complete`, sem requisitos ou critérios de aceite sem tarefa/validação.

## Artefatos examinados

- Especificação, esclarecimento, plano, tarefas e relatório atual dos gates.
- Pacote independente `reviews/review-20261206T233500Z/`, incluindo diff desde `develop`, manifesto e rastreabilidade.
- `OrderQueryService`, `IProductRepository`, `ProductRepository`, modelo de apresentação e `OrderDetailsPage`.
- Testes de projeção para produto com nome presente, ausente e persistido vazio; teste de renderização com prefixo do ID, fallback e ID completo no formulário.
- Evidências dos quatro gates obrigatórios e o estado Spectro.

O pacote também contém uma alteração local preexistente em `.gitignore` (`docs/prints/*`), que não faz parte dos commits da feature e foi excluída da avaliação funcional.

## Requisitos verificados

- `AC-001`: a tabela exibe os oito primeiros caracteres do ID da tarefa.
- `AC-002`: o nome do produto é exibido; nomes vazios ou produtos sem correspondência resultam no ID do produto.
- `AC-003`: o formulário de ação envia o GUID completo da tarefa.
- `AC-004`: quantidade, status e ações continuam presentes.
- `NFR-001`: os dados são projetados para apresentação e não há alteração de persistência.

## Achados

### FINDING-001, FINDING-002 e FINDING-003 — Resolvidos

- `FINDING-001`: resolvido pela projeção `GetNamesByIdsAsync`, que consulta somente os IDs usados e não instancia `Product`; o teste cobre entidade persistida com nome vazio.
- `FINDING-002`: resolvido. Os gates finais mediram 100% das linhas novas e 100% dos branches novos.
- `FINDING-003`: resolvido. A seção de progresso lista todas as tarefas concluídas.

### FINDING-004 — ID de execução desatualizado nas evidências de tarefas

- **Severidade:** Low
- **Categoria:** Consistency
- **Localização:** `tasks.md`, seção `Evidências de execução`.
- **Evidência:** a seção cita `gate-20261206T232448Z`, enquanto o `gates.json` atual aponta para `gate-20261206T232950Z`. Ambos foram aprovados e apresentam os mesmos percentuais; o relatório atual é válido e referencia a revisão correta.
- **Impacto:** a referência textual pode levar alguém a abrir um diretório de evidências anterior.
- **Recomendação:** alinhar o ID textual ao relatório atual na próxima atualização das evidências.
- **Return stage:** `gates`
- **Bloqueante:** não.

## Gates e segurança

- Resultado agregado: `passed`.
- Build: passou com avisos tratados como erros.
- Testes: 451 passaram.
- Segurança de pacotes: nenhum pacote vulnerável reportado.
- Cobertura: linhas 90,79%, branches 75,20%, linhas novas 100,00% e branches novos 100,00%; todos os limiares foram atendidos.
- Revisão manual: a consulta EF é somente leitura e parametrizada por IDs; texto de produto é renderizado por Razor com codificação padrão; ações mantêm o ID completo e antiforgery existente. Nenhuma alteração de autenticação/autorização foi introduzida. Scanner de segredos não foi executado.
- Nenhum achado Critical ou High identificado.

## Riscos residuais

- O scanner de segredos não foi executado. As verificações de pacote e a revisão estática não substituem esse scanner.
- `state.json` mantém o registro histórico de uma execução de cobertura invalidada anterior; a fase atual e o relatório final estão `completed`/`passed`.

## Decisão final

`approved`. O achado Low de referência textual não invalida o relatório final nem os gates. Nenhuma remediação é necessária antes da próxima etapa.
