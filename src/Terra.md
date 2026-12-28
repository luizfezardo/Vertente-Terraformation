# Terra e Overworld • notas de engenharia

A consulta foi feita para identificar conceitos. Não foram incorporados arquivos de código, expressões de configuração, recursos gráficos ou dependências executáveis do Terra.

## Organização e licenças

O [repositório Terra](https://github.com/PolyhedralDev/Terra#licensing) distingue a API e os addons centrais sob MIT das implementações de plataforma e da implementação independente de plataforma sob GPLv3. O pacote [TerraOverworldConfig](https://github.com/PolyhedralDev/TerraOverworldConfig) identifica uma terceira licença, [CC BY 4.0](https://github.com/PolyhedralDev/TerraOverworldConfig/blob/master/LICENSE). Não atribuir a licença da API ao pacote de dados. Em qualquer incorporação futura, conferir o arquivo e a revisão específicos, manter avisos e atender às condições da licença aplicável. O diretório Licencas cobre dependências distribuídas pelo Vertente.

## Decisões para o editor

| Referência | Observação | Aplicação original |
|---|---|---|
| [Pack Overworld](https://github.com/PolyhedralDev/TerraOverworldConfig/blob/master/pack.yml) | O pacote organiza fontes de ruído e uma sequência de etapas. | O DAG de World mantém relevo, erosão, drenagem, clima, edição e flora. Regional.cs concentra os campos e as políticas de superfície. SurfaceCache inclui as seis opções regionais na chave. |
| [Terrain](https://terra.polydev.org/config/development/pack-from-scratch/terrain.html) | O terreno pode ser composto com uma referência vertical e campos adicionais avaliados em X/Z. | Elevation combina continentalidade, cristas, perfil de colinas, deformação, detalhe e peso regional contínuo. O mapa 2D continua editável. As cavernas são avaliadas por bloco. |
| [BiomeProvider](https://terra.polydev.org/config/documentation/objects/BiomeProvider.html) e [presets](https://github.com/PolyhedralDev/TerraOverworldConfig/blob/master/biome-distribution/presets/default.yml) | A distribuição de biomas comporta fontes e modificadores, inclusive rios. | Transition ajusta umidade e temperatura conforme altitude, barreira a oeste, proximidade vertical do nível do mar e ruído de pequena escala. A classificação final é discreta. Não há interpolação volumétrica de biomas. |
| [NoiseChunkGenerator3D](https://github.com/PolyhedralDev/Terra/blob/master/common/addons/chunk-generator-noise-3d/src/main/java/com/dfsek/terra/addons/chunkgenerator/generation/NoiseChunkGenerator3D.java) | As paletas se relacionam com bioma, nível e inclinação. | SurfacePalette expõe rochas em encostas. O resolvedor Block mantém solo, rocha, cavernas e minérios. A edição tem prioridade sobre o material natural. |
| [Overworld](https://github.com/PolyhedralDev/TerraOverworldConfig) | A decoração é organizada separadamente da forma do terreno. | Grove modula a densidade florestal por manchas. O estágio Forest usa a superfície já editada e respeita estradas. Não foi adicionado um gerador geral de estruturas. |

O perfil não interpreta YAML de Terra nem depende de plugins. As novas funções são C# do Vertente e produzem dados para o mesmo adaptador Anvil. O sistema ainda usa um mapa de alturas com uma superfície por coluna, sem todas as possibilidades de um campo de densidade 3D.
