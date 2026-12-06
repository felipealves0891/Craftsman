# Revisão — `add-customer-address`

**Decisão: approved**

## Resumo

A revisão independente do commit `ec5167f5c5c355e0c623b849e062e9e44c8d2aff` não encontrou defeitos críticos ou altos nem lacunas de rastreabilidade. O endereço é opcional, persiste como texto, é atualizado por operação própria e é projetado somente nos detalhes do pedido. A saída Razor codifica o texto e a política de leitura existente protege a rota.

## Artefatos examinados

- `spec.md`, `clarifications.md`, `plan.md`, `tasks.md` e a constituição.
- `gates.json`, as evidências da execução `gate-20261206T173041Z` e a revisão de segurança.
- Snapshot independente em `reviews/review-20261206/`, preparado no commit atual.
- `traceability.json`, com resultado `complete`, todos os requisitos e critérios de aceite ligados.
- Diff do commit contra seu pai, código de domínio, repositórios, mapeamento e migração, projeção/view, testes e auditoria.

Os quatro gates passaram no snapshot. A evidência registra 447 testes aprovados, 90,77% de cobertura de linhas, 75,15% de branches globais, 100% de linhas novas e 100% de branches novos. O snapshot de gates tem outro hash Git porque foi criado numa cópia temporária, mas a evidência de implementação foi comparada com os arquivos do commit e a revisão foi preparada diretamente em `ec5167f`.

## Requisitos verificados

- `FR-001`, `FR-002`, `AC-001`, `AC-002` e `AC-006`: criação opcional, leitura em sessão nova, atualização explícita e preservação ao atualizar contato.
- `AC-003`, `NFR-001` e `CON-002`: migração aditiva e anulável que preserva registros, vínculo do pedido e resolução por nome normalizado. Scripts de subida e reversão cobertos.
- `FR-003`, `AC-004`, `AC-005` e `NFR-003`: endereço no bloco Cliente somente quando presente, conteúdo codificado pelo Razor, acesso permitido e negado, sem linha quando ausente e sem exposição na listagem.
- `NFR-002`: auditoria mantém ação e identificador, omitindo o campo de endereço em criação, alteração e exclusão.
- `CON-001`: fronteira de persistência continua no repositório e configuração EF.

## Achados

Nenhum achado identificado. Não foi necessária tarefa de remediação.

## Riscos residuais

A reversão da migração remove endereços já gravados. A validação de preservação da base anterior foi feita em PostgreSQL 16 descartável com dados sintéticos. O limite de tamanho do endereço segue sem definição de negócio, conforme a especificação, e esta entrega não implementa remoção explícita do endereço.

## Decisão final

`approved`. Nenhuma etapa de remediação necessária.
