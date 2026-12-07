<!-- spectro-managed: true -->
# Tarefas: Endereço do cliente no pedido manual

| ID | Tarefa | Requisito | Critério de aceite | Dependências | Componentes | Status |
|---|---|---|---|---|---|---|
| `TASK-001` | Transportar endereço entre modelo, formulário compartilhado e edição. | `FR-001`, `FR-004`, `FR-005`, `NFR-002` | `AC-001`, `AC-004`, `AC-006`, `AC-007` | Aprovação do plano | `ManualOrderInputModel`, `ManualOrdersController`, `Create.cshtml`, `ManualOrderCreatePage.razor`, `ManualOrderService.GetInputAsync` | completed |
| `TASK-002` | Associar e validar endereço no fluxo de criação e edição de cliente. | `FR-002`, `FR-003`, `FR-006`, `CON-001`, `CON-002`, `CON-003` | `AC-002`, `AC-003`, `AC-008` | `TASK-001` | `ManualOrderService.ResolveCustomerAsync`, `Customer`, `ICustomerRepository`, testes `ManualOperationsTests` | completed |
| `TASK-003` | Remover valores de endereço e entradas pessoais dos logs e diagnósticos. | `NFR-001` | `AC-005` | `TASK-001` | `ManualOrdersController.Create`, `LogData`/payload de logging, testes de privacidade | completed |
| `TASK-004` | Validar critérios de aceite, segurança, regressões e gates configurados. | Todos os requisitos e restrições | `AC-001` a `AC-008` | `TASK-002`, `TASK-003` | Testes de aplicação/interface/controller, gates Spectro, revisão do diff | completed |

## Critérios de conclusão por tarefa

### `TASK-001` — Modelo e formulário

- **Requisitos / aceite:** `FR-001`, `FR-004`, `FR-005`, `NFR-002`; `AC-001`, `AC-004`, `AC-006`, `AC-007`.
- **Dependências:** aprovação deste plano.
- **Componentes:** input model, controller, view Razor, componente estático e projeção de edição no serviço.
- **Conclusão:** campo opcional de texto livre aparece na seção Cliente; o valor segue do modelo para o componente, volta no POST e é carregado do cliente na edição. Reapresentação por erro mantém o valor. Política de escrita, antiforgery e codificação Razor continuam presentes.
- **Testes esperados:** renderização em criação/edição, valor com caracteres HTML, form action/token, binding/reapresentação após falha e projeção de endereço existente.
- **Risco:** quebra da interface compartilhada ou perda do valor em retorno por erro; não ampliar as opções para auto-preenchimento de contatos.

### `TASK-002` — Resolução e persistência do cliente

- **Requisitos / aceite:** `FR-002`, `FR-003`, `FR-006`, `CON-001` a `CON-003`; `AC-002`, `AC-003`, `AC-008`.
- **Dependências:** `TASK-001`.
- **Componentes:** `ManualOrderService.ResolveCustomerAsync` e contratos/entidades de cliente existentes; testes `ManualOperationsTests`.
- **Conclusão:** endereço conta como dado do cliente; nome vazio com endereço informado falha antes de qualquer escrita; cliente novo é criado com endereço; cliente encontrado pelo nome normalizado recebe atualização explícita somente para endereço não vazio; valor omitido/vazio preserva o existente. Nenhum endereço é criado no pedido.
- **Testes esperados:** criação e recuperação de cliente novo; atualização de cadastro existente em Create e Edit; preservação com null/whitespace; rejeição sem nome sem salvar cliente ou pedido; regressão de pedido sem dados do cliente.
- **Risco:** ignorar endereço ao calcular `hasCustomerData`, gravar endereço sem vínculo, ou alterar contatos/endereço por estado desatualizado. Reutilizar `UpdateAddressAsync`, sem migração.

### `TASK-003` — Privacidade dos diagnósticos

- **Requisitos / aceite:** `NFR-001`; `AC-005`.
- **Dependências:** `TASK-001`.
- **Componentes:** criação de `LogData` no controller e registro de erros de `ModelState`.
- **Conclusão:** nenhum valor de endereço é retido em request body, valores tentados, erros ou mensagens de diagnóstico; logs continuam úteis com operação, correlation ID e metadados não sensíveis. A edição continua registrando somente metadados.
- **Testes esperados:** capturar saída de log para sucesso, erro de validação e exceção e confirmar ausência do endereço submetido; confirmar metadados operacionais mantidos. Revisar exceções/mensagens para ausência de eco do input.
- **Risco:** `CreateLog(input)` serializa todo o modelo, e valores de `ModelState` podem guardar dados tentados. Evitar correção parcial que remova o endereço de um dos caminhos apenas.

### `TASK-004` — Regressão e gates

- **Requisitos / aceite:** todos; `AC-001` a `AC-008`.
- **Dependências:** `TASK-002` e `TASK-003`.
- **Componentes:** testes de unidade/aplicação/interface/controller relevantes e comandos definidos em `.spectro/config.yaml`.
- **Conclusão:** cada critério está ligado a teste ou verificação documentada; build, testes, vulnerabilidades e cobertura foram executados conforme configuração, resultados registrados e revisão de segurança preenchida sem achados críticos/altos pendentes.
- **Testes esperados:** suite aplicável, cenários de sucesso/erro, regressões de endereço, privacidade, autorização/antiforgery e codificação segura. Executar `dotnet build --no-restore --warnaserror -v minimal`, `dotnet test --no-restore --no-build`, gate de cobertura configurado e `dotnet list package --vulnerable`.
- **Risco:** diferença entre a constituição e o limiar efetivo configurado de cobertura; registrar os valores e resultados observados sem ajustar thresholds nesta feature.

## Regras de execução

- Não alterar esquema, migrações, detalhes de pedido, cadastro de cliente, integrações ou preenchimento automático de contatos.
- Executar `TASK-001`; depois `TASK-002` e `TASK-003` podem prosseguir independentemente; concluir com `TASK-004`.
- Preservar o endereço quando ausente/vazio; não interpretar ausência como exclusão.
- Não registrar endereço nem valores tentados de `ModelState`. Não inventar limite de caracteres.
- Registrar evidências por tarefa e submeter o estágio de conclusão à aprovação humana configurada.

## Progresso

- `TASK-001` — input model, projeção do endereço ao editar, parâmetro e campo no componente Razor. O teste do componente confirmou o valor e a codificação HTML; 2 testes direcionados passaram.
- `TASK-002` — resolução por nome normalizado, criação e atualização através de `ICustomerRepository.UpdateAddressAsync`, preservação em valor vazio e validação de nome nos POSTs e no serviço. Testes de criação, atualização, projeção de edição, preservação e rejeição passaram.
- `TASK-003` — log de criação passou a registrar somente operação; `ModelState` registra apenas nomes de campos inválidos, sem valores submetidos ou mensagens de erro. Teste de captura de log e os demais testes direcionados passaram (6/6).
- `TASK-004` — build com `--warnaserror` passou sem avisos; suíte completa passou (456 testes); verificação de vulnerabilidades não encontrou pacotes vulneráveis; gate de cobertura passou na cópia Git temporária limpa (90,85% linhas, 75,63% branches, 100% linhas novas e 91,67% branches novos). Revisão final de segurança registrada em `verification.md`.
- Aprovação humana do estágio `completed` recebida do solicitante em 2026-12-07.
- Concluídas: `TASK-001`, `TASK-002`, `TASK-003`, `TASK-004`.
- Bloqueadas: nenhuma.
