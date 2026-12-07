<!-- spectro-managed: true -->
# Esclarecimentos: Endereço do cliente no pedido manual

## DEC-001 — Campo também na edição

- **Severidade:** Major
- **Pergunta:** O campo endereço também deve aparecer ao editar um pedido manual?
- **Decisão:** Sim. O campo será incluído nos formulários de criação e edição; ao editar, deve ser preenchido com o endereço atual do cliente.
- **Justificativa:** Decisão explícita do solicitante em 2026-12-06. O controller atual reutiliza o mesmo formulário para criação e edição.
- **Requisitos afetados:** `FR-001`, `FR-005`, `AC-001`, `AC-007`.
- **Data:** 2026-12-06

## DEC-002 — Endereço informado sem nome do cliente

- **Severidade:** Blocking
- **Pergunta:** Se o operador informar endereço e deixar o nome do cliente vazio, como a criação ou edição deve proceder?
- **Contexto:** Os campos são distintos na interface, mas o endereço será persistido no cadastro `Customer`. O fluxo atual identifica ou cria o cliente pelo nome normalizado, e a entidade `Customer` exige nome. Sem nome, não há como associar o endereço a um cadastro; sem uma validação, o endereço poderia ser ignorado.
- **Decisão:** Exigir o nome do cliente quando o endereço for informado. Rejeitar a submissão com mensagem de validação; não salvar endereço sem vínculo.
- **Justificativa:** Decisão explícita do solicitante em 2026-12-06.
- **Requisitos afetados:** `FR-002`, `FR-003`, `FR-006`, `CON-001`, `CON-002`, `AC-008`.
- **Data:** 2026-12-06
