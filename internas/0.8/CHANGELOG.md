# Histórico de versões

## 0.8.0 • Windows x64

- Cálculo conjunto de rios e lagos manuais, transição de cotas e leitos, margens limitadas pelo terreno original e prévia da alteração combinada.
- Mundo Oceânico com coluna editável de Y −64 a 319, sobreposições, seleção de blocos e embarque inicial por pacote de dados Vanilla.
- Distribuição reduzida a Vertente.exe, README.md e Licencas. Código, documentação técnica, evidências e comparações permanecem separados.
- Testes de regressão em Anvil e no cliente Java 1.20.1. Consulte STATUS.md para o escopo.

## 0.7.0 • Windows x64

- Publicação do level.dat após a validação das regiões, verificação de spawn e metadados DragonFight.
- Relevo Avançado com nova deformação, nascentes e lagos altos opcionais.
- Perfil adaptativo de rios e estradas, lagos nivelados, tabuleiros, prévia de cortes e ampliação consentida.
- Mundo em branco com composição editável e geração por seleção.
- Novas formas de árvores, biblioteca mista, pesos por bioma, acomodação de rochas e menos troncos caídos em novos mundos.
- Ícones, catálogo pesquisável, controles básicos e avançados. Novo exemplo Cruzamento.

## Compilação interna 0.6.0

Continua a versão pública 0.4 com a base interna 0.5. Nenhuma tag pública criada.

- Amostragem de relevo em malha triangular com suporte radial, deformação em escala regional e cristas arredondadas. Atenuação configurável de rios e lagos altos.
- Novos traços de água com ajuste ao desnível, prévia antes da aplicação e diagnóstico de conflitos. Compatibilidade com traços anteriores.
- Busca de spawn em toda a área útil. Auditoria de setores Anvil, reaproveitamento de buffers, cache vertical, cancelamento de ZIP e redução de memória para mapas grandes.
- Ramos articulados, assimetria de copas, afloramentos assentados no piso, espaçamento e cotas para madeira caída. Filtros locais de visualização.
- Adicionados ensaios de 512, 1024 e 2048, validações de spawn e cenários de grande desnível.

## Base interna 0.5.0 • Paisagens e mundo vivo



- Adicionados motor Avançado, geologia configurável, corte vertical e perfis de solo e cobertura. Motor Legado preservado para abrir projetos anteriores.
- Corrigido o viés de drenagem para noroeste nos dois motores. A escavação usa máscaras calculadas depois da acumulação. As saídas na borda permanecem terminais e mapas inteiramente planos não recebem canais artificiais.
- Nova cota global e alternativa por traço, reservatórios subterrâneos e misturas de blocos independentes para leitos, margens e estradas.
- Troncos curvos e afilados, ramos por porte, folhagem nas pontas e em patamares de coníferas. Galeria por espécie, filtros de solo e escala de agrupamento.
- Sub-bosque com plantas baixas e duplas, flores, arbustos, rochedos e madeira caída. Exportação de metades de plantas e ajuste de mapas de altura.
- Adicionados Veredas e Várzea. Estudos reproduzíveis com --study, testes de leitura e capturas com --smoke. Projetos antigos continuam editáveis. A nova geração pode alterar hidrografia e flora.

## 0.4.0 • Árvores e florestas

- A ferramenta Vegetação ganhou modos Automático, Vanilla e Procedural. É possível formar misturas ponderadas e salvar cópias de espécies na biblioteca local.
- Sete predefinições procedurais, cinco formatos de copa e paletas independentes para tronco, galhos, raízes e folhas. A opção Personalizada antiga passa a usar o novo gerador.
- O gerador cria sequências de blocos contíguos, bifurcações, raízes superficiais, folhagem, árvores mortas e troncos caídos. A semente depende da posição e de TreeSeed ou da semente global.
- Distribuição com agrupamentos, clareiras, espaçamento, inclinação, umidade e filtros de bioma e altitude. O traçado viário, a hidrografia e o laço delimitam o espaço disponível.
- Prévia isométrica individual com variações, rotação e inspeção da geometria final implantada. A camada Paisagem representa copas e troncos do mundo.
- Removidos os cortes de 11 e 12 blocos acima do solo no acesso ao mundo e na conversão Anvil. Orientação por eixo nos blocos de madeira e troncos. Folhas persistentes.
- As novas marcas salvam suas configurações em ForestData. O formato de projeto SQLite v1 segue legível. O recálculo de vegetação altera a distribuição de projetos antigos. Guarde uma cópia antes de salvar.
- Adicionados o projeto e o mundo Arboreto e os testes de regressão de geometria, espaçamento, materiais, camada florestal e limite superior Y.

## 0.3 • Hidrografia e relevo

Separação entre Rio e Lago, proteção contra escavação repetida, suavização com preservação de altitude e perfil regional de geração. Consulte Historico-0.3.md.

## 0.2 • Editor

Menu inicial, painéis contextuais, sementes fixas ou aleatórias, concentração mineral e renderização em segundo plano. Consulte Historico-0.2.md.

## 0.1 • Primeira distribuição

Editor, motor de geração, armazenamento e exportação NBT e Anvil. Consulte Historico-0.1.md.





