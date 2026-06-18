# Decision Log

## objective

- Registrar decisões relevantes e seus motivos.

## scope

- Decisões de processo, arquitetura e execução operacional.

## evidence

- Configuração operacional fornecida pelo usuário em 2026-04-13.

## findings

- Decisão 1: usar `/.github/ai` como contexto ativo.
- Decisão 2: usar `/.github/history` para snapshots somente em gatilhos definidos.
- Decisão 3: padronizar seções mandatórias em todos os documentos ativos.
- Decisão 4: registrar histórico de prompts em `/.github/history/prompts_history.yaml` no formato YAML otimizado.

## hypotheses

- O modelo reduz perda de contexto entre tarefas e melhora rastreabilidade.

## next_actions

- Em cada decisão nova, registrar:
  - contexto
  - decisão
  - impacto
  - reversibilidade
- Manter o log de prompts sincronizado com cada nova solicitação do usuário.

## updates_to_active_context

- Log de decisões inicial criado.
- Log atualizado com a decisão de persistência de prompts em 2026-05-11.
- Decisão de migração do histórico de prompts para YAML otimizado registrada em 2026-05-11.
