# Carne Viva

Carniça, essa bolota de carne, está com fome, e esse fofo mercado está no cardápio. Enfrente inimigos, colete itens e ganhe habilidades para garantir que o Carniça não morra de fome.

## Sobre o nome
**Coletor de Cristais** é o nome de desenvolvimento do projeto. Ele começou como um protótipo em que um personagem andava por uma arena coletando cristais. Ao longo dos sprints o jogo ganhou forma: os cristais viraram comida, o personagem virou um monstro de carne que cresce ao comer, a arena virou um supermercado e o jogo ganhou o nome de **Carne Viva**.

O nome de desenvolvimento continua por dentro do projeto: no nome da pasta, no namespace e nos assemblies (`ColetorDeCristais` e `ColetorDeCristais.Testes.EditMode`) e no sistema de itens coletáveis, que no código continua se chamando cristal (`Assets/Scripts/Cristais/`, `Cristal.prefab`, `DefinicaoCristal`). Para quem joga, o nome é Carne Viva (`productName` nas configurações do projeto e `InformacoesDoProjeto.Nome`).

**Outros nomes:** o personagem é o **Carniça** (com artigo masculino: "o Carniça"). Nos scripts, prefabs e materiais ele continua "montrengo" (`VisualMontrengo`, `Montrengo_Corpo`, `Montrengo_Osso`). Na HUD, a investida se chama **Bote**, o ímã **Faro** e os itens **Comida**; no código, os nomes continuam `Investida`, `Ima` e itens.

## O jogo
Jogo 3D visto de cima: no Mercadinho, a câmera segue o Carniça; na Arena, ela é fixa. O Carniça anda pelo mapa e come os itens de comida do chão. Cada item tem um efeito:
- **Coxa** (atributo): acelera o Carniça.
- **Carne crua:** faz o Carniça crescer.
- **Pão** (derrubado das bancadas de pães do Mercadinho): faz o Carniça crescer um pouco menos.
- **Peixe:** aumenta a velocidade e diminui a recarga do Bote.
- **Café** (habilidade ativa): libera o **Bote**, um avanço rápido com tempo de recarga, e faz o Bote **ricochetear**. Cada café a mais dobra os ricochetes.
- **Refrigerante** (derrubado das peças do mercado): permite **carregar** o Bote para ir mais longe.
- **Rosquinha** (habilidade passiva): libera o **Faro**, que puxa a comida próxima.

A partida é em ondas: o objetivo é sobreviver até o tempo da onda acabar; aí vem o chefe da onda, que precisa ser derrotado para passar para a próxima. Cada partida tem 3 ondas, e a última termina no chefe. No Mercadinho, o chefe da onda 1, um faxineiro maior, luta em cena. O Carniça perde tamanho nas batidas e perde a partida se ficar pequeno demais.

O jogo começa no **Mercadinho**, a cena principal: corredores entre gôndolas, carrinhos de compras que empurram o personagem, um fundo com duas entradas e três áreas menores: a dos funcionários, o banheiro e a limpeza. Os itens coletados, menos a carne estragada, dão **experiência**: a cada nível, o jogo para e o jogador escolhe 1 de 3 **ofertas de mercado** (ver "Experiência e evolução"). Na primeira coleta de cada item, o **cartaz** dele aparece ao lado com uma dica, e a **pausa** mostra o efeito completo e os itens obtidos (ver "Avisos de itens e pausa").

Plataforma: Windows. Sem monetização.

### Estado atual
- **Carniça:** anda com teclado ou gamepad, visto de cima. É um monstro de carne (modelo de Joppe Monnens) que começa pequeno (1/3 do modelo, cerca de 0,67 m), pulsa parado e estica, achata e se inclina ao andar.
- **Atributos:** sistema com modificadores permanentes e temporários; a velocidade do Carniça já é um atributo.
- **Comida:** os itens coletáveis têm visual de comida, somem ao ser coletados e são contados.
  - A coxa acelera o Carniça (+30% por 5 s e, ao fim, +0,3 m/s permanente).
  - A carne crua faz o Carniça crescer.
  - O pão, derrubado das bancadas de pães, faz crescer 1/8.
  - O peixe dá +0,2 m/s e tira 0,25 s da recarga do Bote, para sempre.
  - O café libera o Bote (a investida), um avanço rápido com recarga de 5 s (4,375 m na velocidade base), durante o qual o Carniça estica para a frente. O primeiro café já dá 1 ricochete, e cada café a mais dobra: 1, 2, 4, 8...
  - O refrigerante permite segurar o botão para carregar o Bote: com a carga cheia (1 s), ele vai 50% mais longe, e mais com outros refrigerantes.
  - A rosquinha libera o Faro (o ímã), que puxa os itens próximos até o Carniça (os cristais de experiência, pequenos losangos ciano, de mais longe e mais rápido).
  - Os cristais de experiência não têm outro efeito: só dão 1 ponto, no Mercadinho.
- **Experiência e ofertas (só no Mercadinho):** cada cristal coletado dá 1 ponto, e cada comida, café, rosquinha ou produto derrubado, 2. A carne estragada não dá pontos. Aos 3, 9, 27, 81... pontos, o Carniça sobe de nível, o jogo para e o jogador escolhe 1 de 3 ofertas, entre 12 itens. O progresso vale por uma partida. A Arena não tem experiência nem ofertas.
- **Barreira de gelo:** o sorvete, que só existe nas ofertas, bloqueia batidas e deixa lentos os carrinhos próximos.
- **Avisos e pausa (só no Mercadinho):** na primeira coleta de cada item na partida, o cartaz dele aparece à direita por 5 s, com uma dica, sem parar o jogo. Durante uma onda, Esc ou Start pausa e mostra os itens obtidos, com as quantidades, e o efeito completo de cada um. A pausa ainda não tem recomeçar, sair nem opções.
- **Partida:** 3 ondas, de 150 s no Mercadinho e de 120 s na Arena, com cronômetro regressivo no topo da tela; a cada nova onda entram itens novos em posições sorteadas. No fim da onda 1 do Mercadinho, o chefe faxineiro entra e luta, e o jogo continua até ele morrer (ver "Faxineiro"). No fim da onda 3, depois de uma apresentação, o chefe da arena persegue o Carniça, machuca com uma batida forte, perde um membro a cada ponto de vida, come carne para se recuperar e cai com o Bote (ver "Chefe da arena"). O chefe da onda 2 ainda não luta: na vez dele, qualquer tecla conta como vitória.
- **Tamanho como vida:** só se perde ficando pequeno demais. A batida de um carrinho joga o Carniça para trás e o encolhe 1/6, e abaixo de 1/16 é derrota. Cada batida que não derrota tem 33% de chance de derrubar uma carne estragada, que cai em arco no chão e devolve +1/12 de tamanho.
- **Mercadinho:** a cena principal, em escala de supermercado real, com 6 corredores com carrinhos que empurram o Carniça. Dá para andar até todas as áreas: o fundo, com a rosquinha e 10 cristais de experiência, tem duas entradas, pelo meio e pela área dos funcionários, onde fica o café. A nordeste ficam o banheiro e a limpeza. Um Bote contra uma das 78 peças que derrubam itens (gôndolas, bancadas de verduras e de pães, pilhas de latas, bebidas, freezers e geladeiras) derruba um item, que cai em arco até um lugar livre do chão e dá experiência quando é coletado. Nas ondas 2 e 3, os itens novos aparecem só no salão. Os móveis das áreas menores não derrubam itens. Nas ondas 2 e 3, faxineiros entram fora da tela e rondam o mercado (ver "Faxineiro"). No fim da onda 1, o chefe faxineiro entra fora da tela, e a onda 2 só começa quando ele morre. Na vez do chefe da onda 2, ele (o Meat Monstrosity, parado) aparece no fim do corredor central; na onda 3, o mesmo monstro é o chefe da arena e luta. As paredes norte e leste do fundo, a parede a oeste da entrada do meio e a do lado da porta do banheiro têm 10 cartazes de oferta simples e tortos, só como decoração.
- **Sangue (só no Mercadinho):** todo faxineiro que morre, pelo Bote ou comido, deixa uma poça de sangue bordô no chão, que cresce em 0,5 s e fica a partida toda. A do chefe é maior, e poças próximas se unem. Os faxineiros vivos limpam as poças por onde passam. Com o centro do Carniça no sangue, a recarga do Bote passa 4× mais rápido e o chão escorrega. A morte respinga na parede ou no móvel mais próximo, e o Carniça sujo de sangue mancha as paredes e os móveis em que bate (ver "Sangue").
- **Câmera:** no Mercadinho, ela segue o Carniça, para perto das paredes, se afasta quando ele cresce e vai até o chefe na vez dele. O lado de fora é um fundo escuro liso, com uma cor provisória. Na Arena, ela é fixa.
- **Visual:** piso, paredes, prateleiras, carrinhos e comida com modelos da Kenney, nas cores originais; a carne (o Carniça e o chefe) em tons escuros (ver "Tema e paleta"). O Carniça e os itens coletáveis (menos os cristais de experiência) têm um contorno bordô fino, que aparece através das prateleiras. Um anel ciano no chão, em volta do Carniça, mostra quando o Bote está pronto.
- **HUD:** a onda e o tempo no topo, e os ícones do Bote (com a recarga) e do Faro no canto inferior esquerdo. No Mercadinho, o nível e a barra de pontos ficam embaixo, no centro.
- **Ainda não implementados:** outros efeitos na tela e os sons.

## Requisitos
| Item | Versão |
|---|---|
| Unity Editor | 6000.3.28f1 (Unity 6.3 LTS) |
| Unity CLI | `unity` 1.0.x |
| Render pipeline | URP (template `com.unity.template.urp-blank`, "Universal 3D") |
| Editor de scripts | VS Code, com as extensões C# Dev Kit e Unity |
| .NET SDK | 9.0.200 ou superior, necessário para abrir o `.slnx` |
| Git + Git LFS | Git LFS ativado neste repositório |

## Como abrir e rodar
Na raiz do projeto:
```powershell
unity open .
unity status --until-ready --project-path .
```
Na Editor, abra `Assets/Scenes/Mercadinho.unity` (a cena principal, primeira do build) ou `Assets/Scenes/Arena.unity` e aperte Play. Clique na janela Game para ela receber o teclado.

**Controles:**
| Ação | Teclado | Gamepad |
|---|---|---|
| Andar | WASD ou setas | Analógico esquerdo |
| Investida (depois de pegar o café) | Espaço | Gatilho direito (RT/R2) |
| Carregar a investida (depois de um refrigerante) | Segurar e soltar Espaço | Segurar e soltar o gatilho direito |
| Escolher uma oferta | Clique no cartaz, teclas 1, 2 e 3, ou setas/WASD e Enter | Direcional ou analógico e botão Sul (A/X) |
| Pausar e voltar ao jogo (só no Mercadinho, durante uma onda) | Esc | Start |
| Trocar o item na pausa | Mouse, setas ou WASD | Direcional ou analógico |
| Continuar (na vez do chefe) ou recomeçar (no fim) | Qualquer tecla | Qualquer botão |

Depois de clonar o repositório pela primeira vez, rode `git lfs install` (uma vez por máquina) e `git lfs pull` para baixar os binários.

## Como rodar os testes
Os testes são EditMode (NUnit, Unity Test Framework). Rode os comandos na raiz do projeto.

**Editor fechada** (modo batch; a CLI recusa o modo batch se a Editor estiver aberta nesse projeto):
```powershell
unity test . --mode EditMode
```

**Editor aberta:**
```powershell
unity command test run --mode editor --filter ColetorDeCristais.Testes.EditMode --filter-type Assembly --project-path .
```

Na Editor também dá para usar *Window > General > Test Runner*, aba EditMode.

**Ferramentas em Python** (`ferramentas/`, fora da Unity):
```powershell
python -m unittest discover -s ferramentas
```
(`python -m unittest ferramentas.test_montar_apng` também funciona.)

## Estrutura de pastas
| Caminho | Conteúdo |
|---|---|
| `Assets/Scripts/` | Código do jogo. Assembly `ColetorDeCristais` (`ColetorDeCristais.asmdef`), namespace `ColetorDeCristais`. Referencia `Unity.InputSystem`, `UnityEngine.UI` (uGUI, usado na interface mínima da partida), `Unity.RenderPipelines.Core.Runtime` e `Unity.RenderPipelines.Universal.Runtime` (a feature do contorno) |
| `Assets/Scripts/InformacoesDoProjeto.cs` | Classe mínima (nome do jogo), criada com o projeto para validar a estrutura de testes |
| `Assets/Scripts/Atributos/` | Sistema de atributos em C# puro (namespace `ColetorDeCristais.Atributos`): `Atributo`, `Modificador`, `TipoModificador`, `BonusDeAtributo` e `MomentoDoPermanente`. Ver "Atributos e modificadores" abaixo |
| `Assets/Scripts/Movimento/` | Movimento do personagem (namespace `ColetorDeCristais.Movimento`): `CalculadoraDeMovimento` (cálculos puros) e `MovimentoDoJogador` (`MonoBehaviour`). Ver "Movimento do personagem" abaixo |
| `Assets/Scripts/Enquadramento/` | Câmera que segue o personagem (namespace `ColetorDeCristais.Enquadramento`; um namespace `Camera` entraria em conflito com a classe `Camera` da Unity): `EnquadramentoDaCamera`, `MargensDaTela`, `ZoomDaCamera`, `Suavizacao`, `ParametrosDaCamera` e `SeguidorDaCamera` (C# puro), `DefinicaoCamera` (ScriptableObject) e `CameraDoJogador` (`MonoBehaviour`). Ver "Câmera" abaixo |
| `Assets/Scripts/Evolucao/` | Experiência, níveis e ofertas (namespace `ColetorDeCristais.Evolucao`; no código, "nível" já é o mapa, por isso o nome "evolução"): `ParametrosDeExperiencia`, `ProgressoDeExperiencia`, `SorteioDeOpcoes`, `PausaDoJogo`, `HistoricoDeItens` e `FilaDeAvisos` (classes comuns, fora das cenas), `DefinicaoEvolucao` e `OpcaoDeEvolucao` (ScriptableObject), `ExperienciaDoJogador`, `EscolhaDeEvolucao` e `AvisosDeItens` (`MonoBehaviour`). Ver "Experiência e evolução" e "Avisos de itens e pausa" abaixo |
| `Assets/Scripts/Habilidades/` | Habilidades do jogador (namespace `ColetorDeCristais.Habilidades`). Investida: `Investida`, `GatilhoDaInvestida`, `ParametrosDeInvestida`, `ParametrosDeDanoDaInvestida`, `AcertosDaInvestida`, `ReacaoAoInimigo`, `MalhaDeAnel` e `PulsoDoIndicador` (C# puro), `DefinicaoInvestida` (ScriptableObject), `InvestidaDoJogador` e `IndicadorDaInvestida` (`MonoBehaviour`). Ímã: `Ima` e `ParametrosDeIma` (C# puro), `DefinicaoIma` (ScriptableObject) e `ImaDoJogador` (`MonoBehaviour`). Ver "Investida" e "Ímã" abaixo |
| `Assets/Scripts/Partida/` | Partida em ondas (namespace `ColetorDeCristais.Partida`): `CicloDaPartida`, `ParametrosDaPartida`, `EstadoDaPartida`, `ComposicaoDaOnda` , `GeradorDePosicoes` e `RegraDoFimAntecipado` (C# puro), `DefinicaoPartida` (ScriptableObject), `ControladorDaPartida`, `ApresentacaoDoChefe` e `PausaDaPartida` (`MonoBehaviour`). Ver "Partida, ondas e chefes" e "Avisos de itens e pausa" abaixo |
| `Assets/Scripts/Interface/` | HUD, telas e cartazes (namespace `ColetorDeCristais.Interface`): `IndicadorDeHabilidade`, `EstadoDaHabilidade`, `ModoDoCartaz`, `MedidasDosCartazes`, `MedidasDoAviso`, `MedidasDaPausa`, `MedidasDoCartazDeParede` e `PonteiroParado` (C# puro), `HudDaPartida`, `PainelDeEscolha`, `PainelDeItens`, `CelulaDeItem`, `AvisoDoItem`, `CartazDeOferta`, `CartazDeParede` e `FaixaDoCartaz` (componentes), `ElementosDeInterface` (funções comuns para criar a interface por código) e `SistemaDeEventos` (o `EventSystem` das telas). Ver "HUD", "Experiência e evolução", "Avisos de itens e pausa" e "Mercadinho" abaixo |
| `Assets/Scripts/Corpo/` | Corpo do personagem (namespace `ColetorDeCristais.Corpo`): `RegraDeTamanho`, `Tranco`, `Invulnerabilidade`, `DanoNoCorpo`, `ParametrosDeDano`, `ResultadoDaBatida`, `SorteioDeDrop` e `BarreiraDeGelo` (C# puro), `DefinicaoCorpo` e `DefinicaoBarreira` (ScriptableObject), `CorpoDoJogador` e `BarreiraDoJogador` (`MonoBehaviour`). Ver "Corpo e tamanho" abaixo |
| `Assets/Scripts/Combate/` | Vida dos inimigos (namespace `ColetorDeCristais.Combate`): `IRecebeDano`, `Vida` e `ResultadoDoDano` (C# puro) e `VidaDoInimigo` (`MonoBehaviour`). Ver "Vida dos inimigos" abaixo |
| `Assets/Scripts/Inimigos/` | Inimigos (namespace `ColetorDeCristais.Inimigos`): `RondaDoFaxineiro`, `PerseguicaoDoFaxineiro`, `ToqueDoFaxineiro`, `ReacaoAoToque`, `ItensDoFaxineiro`, `ItensSorteados`, `RegraDoReaparecimento`, `ParametrosDoChefeDaArena`, `CaminhoDoChefe`, `MembrosDoChefe`, `MorteDoChefe` e `AlvoDoChefe` (C# puro), `MembroDoChefe` (um item da lista de membros), `MedidaDaCapsula` (a medida com `CapsuleCast`, comum aos inimigos), `LugarDosItens` (o lugar livre para um item derrubado), `DefinicaoFaxineiro`, `DefinicaoReaparecimento` e `DefinicaoChefeDaArena` (ScriptableObject), `Faxineiro`, `DropDoFaxineiro`, `SangueDoFaxineiro`, `ReaparecimentoDosFaxineiros` e `ChefeDaArena` (`MonoBehaviour`). Ver "Faxineiro" e "Chefe da arena" abaixo |
| `Assets/Scripts/Sangue/` | Sangue do chão e das paredes (namespace `ColetorDeCristais.Sangue`): `ParametrosDoSangue`, `Poca`, `CampoDeSangue`, `RecargaNaPoca`, `ManchaDeSangue` e `ManchasDeSangue` (C# puro), `DefinicaoSangue` (ScriptableObject), `SangueNoChao`, `MarcasDeSangue` e `SangueDoJogador` (`MonoBehaviour`). Ver "Sangue" abaixo |
| `Assets/Scripts/Nivel/` | Elementos de nível (namespace `ColetorDeCristais.Nivel`): `Retangulo`, `VaiEVem`, `Empurrao`, `RegraDeQueda` e `EstadoDaPrateleira` (C# puro), `DefinicaoNivel` (ScriptableObject), `ControladorDoNivel`, `CarrinhoVaiEVem`, `PrateleiraSecreta`, `ImpactoDaInvestida` e `MalhaDeNavegacao` (`MonoBehaviour`). Ver "Mercadinho" abaixo |
| `Assets/Testes/EditMode/` | Testes EditMode. Assembly `ColetorDeCristais.Testes.EditMode`, namespace `ColetorDeCristais.Testes`; referencia `ColetorDeCristais`, `UnityEngine.UI` (para testar as telas e os cartazes) e `Unity.InputSystem` (para testar a ação de pausa) e só compila na Editor. Subpastas espelham as de `Assets/Scripts/` (ex.: `Atributos/`, `Movimento/`). `Apoio/` tem o código comum aos testes: `MontagemDeTeste` (cria objetos e lê assets), `CaracteresDaFonte` (lê no arquivo da fonte quais caracteres ela tem) e `AjusteDoTexto` (confere se um texto cabe na área dele) |
| `Assets/Scenes/Mercadinho.unity` | A cena principal (primeira do Build Profile), montada pelo `MontadorDoMercadinho`: o Mercadinho, jogador, câmera, luz. Ver "Mercadinho" |
| `Assets/Scenes/Arena.unity` | A arena de 20×20 m (segunda cena do Build Profile): arena, jogador, câmera, luz |
| `Assets/Scripts/Cristais/` | Cristais coletáveis (namespace `ColetorDeCristais.Cristais`): lógica pura (`EstadoDeColeta`, `ContadorDeColeta`, `CalculadoraDeFlutuacao`, `TrajetoriaDeQueda`), dados (`DefinicaoCristal`, `EfeitoDeCristal`) e componentes (`CristalColetavel`, `ColetorDoJogador`, `GiroEFlutuacao`, `QuedaDoItem`). Ver "Cristais coletáveis" abaixo |
| `Assets/Scripts/Animacao/` | Animação procedural (namespace `ColetorDeCristais.Animacao`): `CalculadoraDeDeformacao`, `ParametrosDeDeformacao` e `PoseDeDeformacao` (C# puro) e `DeformacaoProcedural` (`MonoBehaviour`). Ver "Visual do jogador (Carniça)" abaixo |
| `Assets/Scripts/Contorno/` | Contorno do Carniça e dos itens (namespace `ColetorDeCristais.Contorno`): `MedidaDoContorno` e `ListaSemRepeticao` (C# puro), `ContornoDoObjeto` (`MonoBehaviour`), `ContornoRendererFeature` e `PassoDoContorno` (URP). Ver "Contorno" abaixo |
| `Assets/Shaders/` | Shaders do projeto: `Contorno` (`Hidden/ColetorDeCristais/Contorno`, máscara e composição do contorno) `SangueNoChao` (`ColetorDeCristais/SangueNoChao`, as poças de sangue do chão) e `ManchaDeSangue` (`ColetorDeCristais/ManchaDeSangue`, as manchas nas paredes e nos móveis; ver "Sangue") |
| `Assets/Scripts/Ferramentas/` | Ferramentas de desenvolvimento (namespace `ColetorDeCristais.Ferramentas`): `GravadorDeQuadros`, só da Editor (`#if UNITY_EDITOR`, fica fora do build), grava quadros da câmera do jogo seguindo um `RoteiroDeEntrada` (C# puro, testado). Uso no `ATUALIZACOES.md`. `PlantaDoMercadinho`, `PecaGirada`, `LugarDoCartaz` e `CorteDoPiso` (C# puro, testados) e `MontadorDoMercadinho` (só da Editor) calculam e montam a cena do Mercadinho (ver "Mercadinho"). `GeradorDeIcones` (só da Editor) cria as imagens dos cartazes a partir de modelos e prefabs (ver "Experiência e evolução"). `RecorteDaMalha` (C# puro, testado) e `CortadorDeMembros` (só da Editor) recortam do modelo do chefe da arena os pedaços dos membros e criam os itens deles (ver "Chefe da arena") |
| `Assets/Scripts/Tema/` | Tema visual (namespace `ColetorDeCristais.Tema`): `PaletaDoTema` (as cores decididas do lado sanguinolento) e `CoresDoCartaz` (as cores dos cartazes e da tela de pausa). Ver "Tema e paleta" abaixo |
| `Assets/Prefabs/Cristal.prefab` | Prefab base do item coletável: trigger, coleta e visual animado (losango ciano) |
| `Assets/Prefabs/Comida_Carne.prefab`, `Comida_CarneEstragada.prefab` (variante da carne, com o material `CarneEstragada`), `Comida_Peixe.prefab`, `Comida_Coxa.prefab`, `Comida_Cafe.prefab`, `Comida_Rosquinha.prefab` | Prefab Variants de `Cristal` com modelos de comida do Food Kit (ver "Cristais coletáveis") |
| `Assets/Prefabs/Cristal_Experiencia.prefab` | Prefab Variant de `Cristal` para os cristais de experiência: definição `Experiencia` e visual com 1/4 do tamanho (ver "Cristais coletáveis") |
| `Assets/Prefabs/VisualMontrengo.prefab` | Visual do jogador: o modelo do Carniça com a `DeformacaoProcedural`, sem colisão (ver "Visual do jogador (Carniça)") |
| `Assets/Prefabs/VisualChefeTutorial.prefab` | Visual do chefe do Mercadinho (o Meat Monstrosity), animado e sem colisão (ver "Partida, ondas e chefes") |
| `Assets/Prefabs/Membro_BracoEsquerdo.prefab`, `Membro_BracoDireito.prefab`, `Membro_Cabeca.prefab` | Prefab Variants de `Cristal`, criadas pelo `CortadorDeMembros`: os pedaços dos membros do chefe da arena, com a definição `MembroDoChefe`, a `Gema` desligada e o filho `Visual/Membro` com a malha recortada do modelo e os materiais dele, com o maior lado em 0,8 m |
| `Assets/Prefabs/ChefeTutorial.prefab` | Variante do `VisualChefeTutorial`: o chefe da arena do Mercadinho, com colisão, vida 3 e o `ChefeDaArena`. No Mercadinho, a instância `ChefeTutorial` aparece na vez do chefe da onda 2 e luta na onda 3 (ver "Chefe da arena") |
| `Assets/Prefabs/Faxineiro.prefab` | O faxineiro, primeiro inimigo do Mercadinho: colisão, vida, ronda, perseguição, itens, poça de sangue da morte e limpeza das poças e o modelo `character-employee` animado. Entra no Mercadinho pelo reaparecimento das ondas 2 e 3 (ver "Faxineiro") |
| `Assets/Prefabs/FaxineiroChefe.prefab` | Variante do `Faxineiro`: o chefe da onda 1 do Mercadinho, com 2× o tamanho, vida 3 e a definição `FaxineiroChefe` (ver "Faxineiro") |
| `Assets/Prefabs/ArenaVisualKenney.prefab` | Visual da Arena: piso e paredes do Mini Shop, sem colisão (ver "Movimento do personagem") |
| `Assets/Prefabs/Produto_Lata.prefab`, `Produto_Refrigerante.prefab`, `Produto_Garrafa.prefab`, `Produto_Biscoito.prefab`, `Produto_Pao.prefab`, `Produto_Tomate.prefab`, `Produto_Picole.prefab` | Prefab Variants de `Cristal` com modelos do Food Kit: os produtos que caem das peças do Mercadinho |
| `Assets/Terceiros/Kenney/` | Assets de terceiros da Kenney (CC0): `FoodKit/`, `MiniShop/` e `FurnitureKit/`, em FBX, com o `License.txt` de cada pacote. Os modelos dos dois primeiros usam o material `colormap` do próprio FBX, com a textura `Textures/colormap.png` (ver "Tema e paleta"). Os 10 do `FurnitureKit`, usados nos móveis do Mercadinho, têm só cores nos materiais do próprio FBX, sem textura. Créditos em [`CREDITOS.md`](CREDITOS.md) |
| `Assets/Terceiros/JoppeMonnens/CronenbergMonster/` | Modelo do Carniça (CC BY 4.0, crédito obrigatório): `CronenBergFinal.fbx`, `Texturas/` (cor e normal originais e o mapa metálico+suavidade combinado, importados em 1K), `Materiais/` (`Montrengo_Corpo`, `Montrengo_Osso`, URP Lit) e `LICENSE.txt` com a atribuição e as modificações |
| `Assets/Terceiros/Lu1X-F34/MeatMonstrosity/` | Modelo do chefe do Mercadinho (CC BY 4.0, crédito obrigatório): `Meat.fbx` (com esqueleto e as animações `idle_2` e `walk`), `Texturas/` (`Meat1_Color`, `Meat2_Color`, 1K), `Materiais/` (`Chefe_Carne1`, `Chefe_Carne2`, URP Lit), `Membros/` (as malhas dos pedaços dos membros, recortadas do modelo pelo `CortadorDeMembros`) e `LICENSE.txt` com a atribuição e as modificações |
| `Assets/Terceiros/EduardoRamalho/OfertaDoDia/` | Fonte **Oferta do Dia**, usada na tela de ofertas, no cartaz lateral, na tela de pausa e nos cartazes das paredes: `Oferta-do-Dia.ttf` e o PDF com os termos, sem modificação, e `LICENSE.txt` com o resumo. Há uma pendência sobre a inclusão do arquivo (ver "Créditos e licenças") |
| `Assets/Icones/` | As 20 imagens dos cartazes (PNG com fundo transparente, importadas como sprite, com mipmaps), criadas pelo `GeradorDeIcones`: 17 a partir dos modelos do Food Kit, e `Cristal`, `CarneEstragada` e `MembroDoChefe` a partir dos prefabs `Cristal_Experiencia`, `Comida_CarneEstragada` e `Membro_BracoEsquerdo` |
| `Assets/Animacoes/` | Animator Controllers: `ChefeTutorial` (estados `Parado`, o padrão, e `Andando`, trocados pelo bool `Andando`) e `Faxineiro` (`Parado`, `Andando` e `Morrendo`; ver "Faxineiro") |
| `Assets/Dados/Cristais/` | Assets `DefinicaoCristal`: `Carne` (a carne crua, que faz crescer), `CarneEstragada` (cresce menos), `CristalBase` (a definição padrão do prefab base, sem efeito), `Peixe`, `Coxa`, `Cafe`, `Rosquinha`, `Experiencia` (cristais de experiência) e os produtos derrubados: `Lata`, `Refrigerante`, `Garrafa`, `Biscoito`, `Pao`, `Tomate` e `Picole`, e `MembroDoChefe` (os pedaços dos membros do chefe da arena). Em `Efeitos/`, os assets de efeito, usados pelos itens do chão e pelas ofertas (ver "Cristais coletáveis" e "Experiência e evolução") |
| `Assets/Dados/Evolucao/` | `Evolucao` (`DefinicaoEvolucao`: metas, quantidade de ofertas e lista de itens) e uma `OpcaoDeEvolucao` para cada cartaz: os das 12 ofertas (`OpcaoCarne`, `OpcaoCafe`...) e 8 só de aviso, sem efeitos e fora da lista (`CartazLata`, `CartazGarrafa`, `CartazBiscoito`, `CartazTomate`, `CartazPicole`, `CartazCristal`, `CartazCarneEstragada` e `CartazMembroDoChefe`) |
| `Assets/Dados/Corpo/` | Assets `Corpo` (`DefinicaoCorpo`): o tamanho inicial e mínimo do personagem e o dano das batidas (tranco e invulnerabilidade); e `Barreira` (`DefinicaoBarreira`): a recarga, o raio, a lentidão e o anel da barreira de gelo |
| `Assets/Dados/Inimigos/` | Asset `Faxineiro` (`DefinicaoFaxineiro`): a velocidade, a folga para virar, o tempo caído, o toque (alcance, dano, tranco e tamanho para comer), as distâncias da perseguição e os itens da morte do faxineiro. Asset `FaxineiroChefe` (`DefinicaoFaxineiro`): os mesmos valores, com 4 carnes, sem drop aleatório e sem ser comido. Asset `ChefeDaArena` (`DefinicaoChefeDaArena`): a velocidade, a folga, o toque (alcance, dano e tranco), a carne que ele come, os membros, a morte e a queda dos itens do chefe da arena. Asset `ReaparecimentoDosFaxineiros` (`DefinicaoReaparecimento`): o prefab, o prefab do chefe, a primeira onda, o intervalo, o máximo de vivos, a margem da tela, a folga em volta e as tentativas do reaparecimento |
| `Assets/Dados/Sangue/` | Asset `Sangue` (`DefinicaoSangue`): a largura, a variação da borda, a folga da união e o tempo para espalhar das poças de sangue, o ritmo da recarga do Bote e a aceleração do Carniça no sangue, a limpeza dos faxineiros e as manchas nas paredes (ver "Sangue") |
| `Assets/Dados/Habilidades/` | Assets de valores das habilidades: `Investida` (`DefinicaoInvestida`) e `Ima` (`DefinicaoIma`) |
| `Assets/Dados/Partida/` | Assets `DefinicaoPartida`, com o cronômetro, as ondas e os itens novos de cada onda: `PartidaDoMercadinho` (3 ondas), `Partida` (a da Arena, 3 ondas, também usada em testes) e `PartidaTutorial` (1 onda com fim antecipado), que nenhuma cena usa, só os testes `EscolhaDeEvolucaoTestes`, `FimDaOndaComBoteTestes` e `PausaDaPartidaTestes` |
| `Assets/Dados/Camera/` | Asset `Mercadinho` (`DefinicaoCamera`): os ângulos, o zoom, a suavidade, as margens da tela e a cor do fundo da câmera do Mercadinho. Os limites dela ficam no asset de nível |
| `Assets/Dados/Nivel/` | Asset `Mercadinho` (`DefinicaoNivel`): a lista de vãos (vazia), a área dos itens novos, as áreas sem itens novos, os limites da câmera, a velocidade dos carrinhos e os produtos das gôndolas. Os vãos, as áreas e os limites da câmera são gravados pelo `MontadorDoMercadinho`. Asset `NavegacaoDoMercadinho` (`NavMeshData`): a malha de navegação do chefe da arena, gerada pelo `MontadorDoMercadinho` (ver "Chefe da arena") |
| `Assets/Materiais/` | Materiais URP Lit: `Chao`, `Mureta`, `Jogador`, `NarizJogador`, `Cristal`, `Vao` (quase preto, para o fosso de um vão; hoje, nenhuma cena usa) e `CarneEstragada` (verde-acinzentado, cor chapada); URP Unlit: `AnelInvestida` (ciano, o anel da investida) e `AnelBarreira` (azul-claro, o anel da barreira de gelo); com o shader `ColetorDeCristais/SangueNoChao`: `SangueNoChao` (bordô, as poças de sangue); com o shader `ColetorDeCristais/ManchaDeSangue`: `ManchaDeSangue` (bordô, as manchas nas paredes e nos móveis). Os modelos da Kenney usam os materiais dos próprios FBX |
| `Assets/Settings/` | Assets do URP (pipelines PC e Mobile, renderers com a feature `Contorno`, volume profiles) |
| `Assets/InputSystem_Actions.inputactions` | Ações do Input System (vindas do template). O personagem usa `Player/Move` e `Player/Investida`; a pausa, `Player/Pausar` (Esc e Start); e as telas de ofertas e de pausa, o mapa `UI`. É o asset de ações do projeto (*Project Settings > Input System Package*) |
| `Packages/` | `manifest.json` e lock dos pacotes UPM. Inclui `com.unity.pipeline` (liga a CLI à Editor) e `com.unity.test-framework` |
| `ProjectSettings/` | Configurações do projeto |
| `CREDITOS.md` | Créditos e licenças de todos os assets de terceiros |
| `ATUALIZACOES.md` | Registro das atualizações do jogo, em ordem, com imagens |
| `docs/atualizacoes/` | Imagens e animações (APNG) do registro de atualizações (Git LFS) |
| `ferramentas/` | Ferramentas de apoio em Python, sem pacotes extras. `montar_apng.py` junta PNGs num PNG animado: lê os quadros em ordem natural do nome, ignora a própria saída se ela estiver na pasta, copia paleta e chunks de cor e guarda só a região alterada de cada quadro (RGB/RGBA de 8 bits). Tem testes (`test_montar_apng.py`) |

Pastas geradas (`Library/`, `Temp/`, `Logs/`, `UserSettings/`, `obj/`, `.csproj`, `.slnx`) estão no `.gitignore`.

## Atributos e modificadores
Código em `Assets/Scripts/Atributos/`, C# puro, sem `MonoBehaviour` e sem dependência da Unity. Um `Atributo` (ex.: velocidade) tem um **valor base** e uma lista de **modificadores**, permanentes ou temporários; o **valor final** é recalculado quando algo muda.

**Tipos de modificador** (`TipoModificador`). Nos percentuais, o valor é uma fração: `0.1` = 10%.
| Tipo | Efeito | Dois modificadores de `0.1` |
|---|---|---|
| `Plano` | Soma ao valor base | +0,2 |
| `PercentualAditivo` | Os percentuais se somam e o total multiplica uma vez | ×1,2 |
| `PercentualMultiplicativo` | Cada um multiplica de forma independente | ×1,21 |

**Ordem de aplicação** (fixa, não depende da ordem em que os modificadores foram adicionados):
```
final = (base + Σ planos) × (1 + Σ percentuais aditivos) × Π (1 + percentual multiplicativo)
final = limitar(final, ValorMinimo, ValorMaximo)
```

**Regras:**
- Valores negativos são aceitos na base e nos modificadores (reduzem o atributo). Um multiplicativo de `-1` zera o valor.
- Os limites `ValorMinimo`/`ValorMaximo` são opcionais (padrão: sem limite) e valem só para o valor final. Sem limites, o valor final pode ficar negativo.
- Valores NaN ou infinitos geram `ArgumentException`; mínimo maior que máximo também.
- A remoção é pela instância do modificador (`RemoverModificador`), por origem (`RemoverModificadoresDaOrigem`, ex.: tudo que um item concedeu) ou total (`RemoverTodosModificadores`). Adicionar duas vezes a mesma instância, ou adicionar uma instância que está agendada, gera `InvalidOperationException`. `Modificadores` e `ModificadoresAgendados` são somente leitura: só mudam pelos métodos do atributo.

**Permanentes e temporários:**
- Sem `duracao`, o modificador é **permanente**: só sai quando é removido.
- Com `duracao` (segundos, finita e maior que zero), o modificador é **temporário**. O tempo só passa quando quem usa o atributo chama `Atualizar(deltaTempo)` (ex.: uma vez por quadro com `Time.deltaTime`). Quando o tempo restante chega a zero, o modificador é removido e o valor final volta a ser calculado. `Atualizar` devolve quantos modificadores expiraram.
- `TentarObterTempoRestante(modificador, out tempo)` informa quanto falta (útil para a interface).
- **Renovação por grupo:** quando dois cristais temporários com o mesmo modificador são coletados, o tempo reseta e os modificadores se somam. Um temporário pode ter um `grupo` (texto, ex.: o tipo de cristal). Ao adicionar um temporário de um grupo que já está ativo, **todos** os temporários desse grupo voltam à duração completa do novo modificador, e os efeitos continuam somados. Por isso eles expiram juntos. Temporários sem grupo têm tempos independentes. Grupo só é aceito em temporários (`ArgumentException` em permanentes). Espaços nas pontas do grupo são removidos, e um grupo vazio ou só com espaços conta como sem grupo.

**Agendados para o fim de um grupo:** `AgendarAoFimDoGrupo(grupo, modificador)` guarda um modificador fora do cálculo até o grupo não ter mais temporários ativos. Aí ele entra no atributo (ex.: um bônus permanente que só vale depois que o efeito temporário acaba). Se o grupo já não tiver temporários, ele entra na hora. Renovar o grupo adia todos os agendados dele para o novo fim. A verificação acontece sempre que um modificador sai do atributo (expirou ou foi removido). O grupo é comparado sem os espaços nas pontas, como no `Modificador`. `ModificadoresAgendados` lista os que estão esperando. `RemoverModificadoresDaOrigem` também descarta os agendados da origem, e `RemoverTodosModificadores` descarta todos.

**Bônus de itens (`BonusDeAtributo`):** descreve o que um item faz num atributo, em duas partes opcionais (valor zero desliga a parte):
- **temporária:** tipo, valor, duração e grupo (obrigatórios quando há parte temporária);
- **permanente:** tipo, valor e `MomentoDoPermanente`: `AoAplicar` (entra junto) ou `AoFimDoTemporario` (agendada para o fim do grupo da parte temporária).

`AplicarEm(atributo, origem)` cria modificadores novos a cada chamada. Coletar de novo durante o efeito soma a parte temporária e reinicia o tempo (regra do grupo). Com `AoFimDoTemporario`, cada coleta agenda mais uma parte permanente, e todas entram juntas no fim. Combinações inválidas (temporário sem duração ou sem grupo, permanente esperando um temporário que não existe, valores não finitos) geram `ArgumentException`.

**Exemplo** (números ilustrativos, não são valores de jogo):
```csharp
var velocidade = new Atributo(valorBase: 5f, valorMinimo: 0f);

// Permanente, removido pela origem
var bonus = Modificador.PercentualAditivo(0.2f, origem: itemQueConcedeu);
velocidade.AdicionarModificador(bonus);                   // ValorFinal == 6
velocidade.RemoverModificadoresDaOrigem(itemQueConcedeu); // volta a 5

// Temporários do mesmo grupo: somam e o tempo reseta
velocidade.AdicionarModificador(Modificador.Plano(1f, duracao: 4f, grupo: "cristal-velocidade")); // 6
velocidade.Atualizar(3f);                                                                         // falta 1 s
velocidade.AdicionarModificador(Modificador.Plano(1f, duracao: 4f, grupo: "cristal-velocidade")); // 7, os dois com 4 s
velocidade.Atualizar(4f);                                                                         // os dois expiram: 5

// Bônus com parte permanente que só entra no fim do temporário
var bonusDeItem = new BonusDeAtributo(TipoModificador.PercentualAditivo, 0.5f, 2f, "item",
                                      TipoModificador.Plano, 1f, MomentoDoPermanente.AoFimDoTemporario);
bonusDeItem.AplicarEm(velocidade); // 7,5 (5 × 1,5); o +1 fica agendado
velocidade.Atualizar(2f);          // o temporário expira e o +1 entra: 6
```

Os valores concretos de cada atributo e item (base, bônus, limites, durações e quais cristais são temporários) não fazem parte deste sistema: ficam nos componentes e assets que o usam.

## Movimento do personagem
**Como funciona no jogo:** controles por teclado (WASD/setas) e gamepad (analógico esquerdo); velocidade base 3,5 m/s, com controle imediato (no sangue do Mercadinho, o chão escorrega; ver "Sangue"); o personagem gira suavemente para a direção do movimento (720°/s); arena 20×20 m com piso em placas e paredes do Mini Shop (Kenney); câmera inclinada a 60° nas duas cenas (ver "Câmera").

**Código** (`Assets/Scripts/Movimento/`):
- `CalculadoraDeMovimento` (estática, sem `MonoBehaviour`, testada em EditMode):
  - `CalcularDeslocamento(entrada, velocidade, deltaTempo)`: a entrada 2D vira um deslocamento no chão (x da entrada → X do mundo, y da entrada → Z). A entrada é limitada a tamanho 1, então a diagonal do teclado não é mais rápida. Velocidade negativa conta como zero.
  - `TentarCalcularAnguloAlvo(entrada, out angulo)`: ângulo Y para onde olhar (0° = +Z, 90° = +X). Entradas menores que `EntradaMinima` (0,01) não giram o personagem.
  - `GirarEmDirecao(atual, alvo, velocidadeAngular, deltaTempo)`: gira pelo caminho mais curto sem passar do alvo.
  - `Deslizar(atual, desejada, aceleracao, deltaTempo)`: leva a velocidade atual em direção à desejada, mudando no máximo `aceleracao × deltaTempo` por quadro, sem passar dela. O y é ignorado. Valores não finitos e aceleração ou tempo negativos geram `ArgumentException`.
- `MovimentoDoJogador` (`MonoBehaviour`, exige `CharacterController`): lê a ação, chama a calculadora, aplica com `CharacterController.Move` e ajusta a rotação. Não tem lógica própria.
  - `LerEntrada()`: lê a entrada de movimento na hora, direto da ação. A investida usa como direção; como ela roda antes deste componente, assim recebe a entrada do próprio quadro.
  - `Suspenso`: enquanto for `true`, o componente não move nem gira o personagem, mas continua chamando `Velocidade.Atualizar` (os efeitos temporários continuam perdendo tempo). A investida liga no início do avanço e desliga no fim; ela só escreve na flag nessas duas transições.
  - `SoGirar`: enquanto for `true`, o personagem fica parado, mas continua girando para o lado da entrada. A investida liga enquanto está sendo carregada. No chão escorregadio, ela só tira a entrada: o personagem desliza até parar.
  - **Chão escorregadio:** `Escorregar(aceleracao)` (em m/s², finita e maior que zero; senão, `ArgumentException`) liga e `PararDeEscorregar()` desliga; `Escorregando` diz o estado. Escorregando, a velocidade do andar (`VelocidadeDoAndar`) muda pelo `Deslizar` e, depois do `Move`, vira a velocidade real do `CharacterController`: bater numa parede tira a parte que ia contra ela, e a parte ao longo dela continua. Fora dele, a velocidade é sempre a pedida pela entrada, como antes. `Suspenso` zera a velocidade, e `ZerarVelocidade()` também: o próximo quadro começa parado.

**Decisões técnicas:**
- A velocidade é um `Atributo` (`MovimentoDoJogador.Velocidade`), criado no `Awake` com o valor base do Inspector e mínimo 0. Itens aplicam modificadores nele. O componente chama `Velocidade.Atualizar(Time.deltaTime)` a cada quadro, então modificadores temporários expiram sozinhos. Mudar o valor base no Inspector durante o Play não tem efeito (use `Velocidade.ValorBase`).
- O `CharacterController` ignora passos menores que o *Min Move Distance* dele. No chão escorregadio, partindo do repouso com quadros curtos, o passo pedido pode ficar abaixo disso: nesse caso, a velocidade pedida continua, em vez de virar a velocidade real (zero), senão o personagem nunca sairia do lugar.
- `CharacterController` em vez de `Rigidbody`: colide com as muretas sem precisar de física, e continua funcionando com triggers para coletar itens. Não há gravidade nem pulo: o deslocamento é sempre horizontal (o chão é plano).
- A entrada vem por `InputActionReference` (campo **Acao Mover** no Inspector), apontando para `Player/Move` no `InputSystem_Actions`. O componente habilita a ação no `OnEnable`.
- "Para cima" no controle anda para +Z, que é para onde a câmera olha nas duas cenas: a do Mercadinho se move, mas não gira. A câmera da Arena não tem script: é só a `Main Camera` posicionada.

**Como a cena foi montada** (para reproduzir na Editor):
1. **Cena:** `Assets/Scenes/Arena.unity` partiu da cena de exemplo do modelo URP da Unity, que já vinha com `Directional Light`, `Global Volume` e `Main Camera` (essa cena de exemplo não está mais no projeto). Em *File > Build Profiles*, a Arena é a segunda cena, depois do Mercadinho.
2. **Materiais:** em `Assets/Materiais`, *Create > Material* (shader *Universal Render Pipeline/Lit*), mudando só a *Base Map* (cor): `Chao` cinza claro, `Mureta` cinza escuro, `Jogador` azul, `NarizJogador` branco.
3. **Arena:** um GameObject vazio `Arena` com cubos (*GameObject > 3D Object > Cube*):
   | Objeto | Position | Scale |
   |---|---|---|
   | `Chao` | (0, -0,1, 0) | (20, 0,2, 20) |
   | `MuretaNorte` / `MuretaSul` | (0, 0,5, ±10,25) | (21, 1, 0,5) |
   | `MuretaLeste` / `MuretaOeste` | (±10,25, 0,5, 0) | (0,5, 1, 20) |

   O topo do chão fica em y = 0 e as muretas ficam por fora da área de 20×20. Os cubos mantêm o `Box Collider` padrão (é ele que segura o jogador) e estão marcados como *Static*.

   **Visual da arena (Kenney):** os cubos são só colisão. O `Mesh Renderer` deles está desligado (desmarque o componente no Inspector). O que aparece é `Arena/VisualKenney`, uma instância do prefab `Assets/Prefabs/ArenaVisualKenney.prefab`. Com as peças dentro de um prefab, a cena guarda uma referência só, e não 484 objetos. Para mudar o visual, abra o prefab com dois cliques. Ele tem modelos do Mini Shop arrastados de `Assets/Terceiros/Kenney/MiniShop/`, todos *Static* e sem collider:
   - `Piso`: 400 placas `floor` (1×1 m), de (-9,5; 0; -9,5) a (9,5; 0; 9,5), de metro em metro.
   - `Paredes`: 20 peças `wall` (1 m de largura, 1 m de altura, 0,6 m de espessura) por lado, a 10,3 m do centro. Assim a face interna fica no limite de 10 m. Rotação Y: norte 180°, sul 0°, leste 270°, oeste 90°. Nos quatro cantos há uma `column`.

   Separar colisão e visual permite trocar o visual da arena sem mexer na física.
4. **Jogador:** *3D Object > Capsule* em (0, 1, 0), tag `Player`.
   - Remova o `Capsule Collider` e adicione um `Character Controller` (*Height* 2, *Radius* 0,5, *Center* (0, 0, 0)). O `Character Controller` já faz a colisão.
   - Filho `Nariz`: um cubo em (0, 0,5, 0,45), escala (0,3, 0,2, 0,3), sem `Box Collider` e com o material `NarizJogador`. Ele mostrava para onde a cápsula estava virada.
   - Adicione o componente `MovimentoDoJogador`. Em **Acao Mover**, escolha `Player/Move` (clique no círculo ao lado do campo). Deixe **Velocidade Base** em 3,5 e **Velocidade De Giro** em 720.
   - **Visual do Carniça:** desligue o `Mesh Renderer` da cápsula e desative o `Nariz`. Arraste o prefab `VisualMontrengo` para dentro do `Jogador`, em (0, -1, 0), que é a base do `Character Controller` (os pés). Detalhes em "Visual do jogador (Carniça)".
5. **Câmera:** `Main Camera` com *Rotation* (60, 0, 0), *Position* (0, 19,27, -13,06) e *Field of View* 60. Com esses valores, a arena inteira cabe numa tela 16:9.

**Input System:** o pacote `com.unity.inputsystem` e o asset de ações já vêm no template. Em *Edit > Project Settings > Player > Active Input Handling*, o projeto usa só o Input System novo. Para ver ou mudar os botões, dê dois cliques em `InputSystem_Actions` e abra o mapa **Player > Move**: ele tem os bindings *WASD*, setas e *Left Stick* do gamepad. A ação **Player > Investida** (tipo *Button*) tem *Space* (esquema Keyboard&Mouse) e *Right Trigger* do gamepad (esquema Gamepad).

## Câmera
**Como funciona no jogo:** na **Arena**, a câmera é fixa e mostra o mapa inteiro. No **Mercadinho**, ela olha de cima (60°) e segue o Carniça. Quando não dá para cumprir tudo, vale esta ordem:
1. **Durante a onda, o Carniça fica na área segura da tela:** a pelo menos 8% da largura dos lados e 20% da altura de cima e de baixo, longe do cronômetro, dos ícones e da barra de nível. A exceção é a volta do chefe (0,6 s).
2. **Aparece o mínimo do lado de fora:** a câmera para perto das paredes.
3. **O Carniça fica no centro.**

- **Movimento:** suave. Num Bote, se a câmera ficar para trás, ela acompanha para o Carniça não sair da área segura. Num nível com vão (hoje, nenhum tem), ela não desce quando ele cai.
- **Zoom:** começa a 7,8 m, com cerca de 16 m de piso no meio da tela em 16:9, e se afasta até 9,7 m (cerca de 20 m) entre os tamanhos 1/3 e 1. Acima de 1, não se afasta mais. Se o Carniça encolher, ela se aproxima, mas nunca mais que no começo. A carne do ponto de partida é coletada logo no início, então a câmera já se afasta um pouco (8,2 m no tamanho 0,5).
- **Chefe:** na vez dele, a câmera vai até ele em 0,6 s e fica lá. Na luta com o chefe faxineiro, ela continua seguindo o Carniça. Ela volta no mesmo tempo quando a onda seguinte começa ou na vitória. Na volta, a onda já começou: se o Carniça estiver longe, pode ficar fora da tela em parte desse tempo. O texto da vez do chefe, no meio da tela, passa por cima dele.
- **Ofertas e pausa:** a câmera para junto com o jogo.
- **Lado de fora:** fundo liso #14090B, quase preto. Ele ainda aparece um pouco nos lados, na parte de cima da tela; no canto que falta no nordeste; e, mais que tudo, na entrada chanfrada. Nas capturas em 16:9, com a distância inicial, ocupa até cerca de 2% da tela nos pontos conferidos longe da entrada e cerca de 16% no pior ponto, junto da parede chanfrada. O céu continua só na iluminação.

A cor do fundo é **provisória**.

**Código** (`Assets/Scripts/Enquadramento/`):
- `EnquadramentoDaCamera` (struct, C# pura): recebe inclinação, lente, proporção da tela, distância e `MargensDaTela`.
  - `Avanco(linha)` e `MeiaLargura(avanco)` dizem quanto do chão aparece em cada linha da tela: embaixo, a tela mostra menos chão que em cima.
  - `Mirar(ponto, limites)` escolhe o ponto do chão para onde a câmera olha, com as três prioridades. O limite dos lados usa a **linha da tela onde o ponto está**. Sem isso, o Carniça poderia sair da tela perto da frente, onde aparece menos chão. Se o mapa for menor que a área visível, ele fica no meio, sem tirar o ponto da área segura.
  - `Segurar(mira, ponto)` só muda a mira se o ponto tiver saído da área segura. `Posicao(mira)` é o lugar da câmera.
  - A inclinação precisa ser maior que metade da lente, para a borda de cima da tela chegar ao chão. Valores inválidos lançam `ArgumentException`, aqui e nas outras classes.
- `ZoomDaCamera` (struct, C# pura): `Distancia(tamanho)`, linear entre os dois tamanhos e constante fora deles.
- `Suavizacao` (estática, C# pura): `Fracao(tempo, deltaTempo)` é 1 − e^(−deltaTempo ÷ tempo), então, com o alvo parado, o resultado não depende da taxa de quadros. `Andar` e `Curva` fazem a ida e a volta do chefe, que começa e termina devagar.
- `SeguidorDaCamera` (C# pura): junta tudo. `Posicionar` vai direto para o lugar, e `Atualizar` anda um quadro. Com tempo zero, a câmera não desliza.
- `ParametrosDaCamera` (struct) reúne os valores já conferidos, e `DefinicaoCamera` (ScriptableObject, menu *Create > Coletor de Cristais > Definição de Câmera*) os guarda: *Inclinacao*, *Lente*, *Distancia Inicial*, *Distancia Maxima*, *Tamanho Inicial*, *Tamanho Final*, *Tempo Para Seguir* (0,15 s), *Tempo Do Zoom* (0,5 s), *Tempo Ate O Chefe* (0,6 s), *Margem Dos Lados*, *Margem De Cima*, *Margem De Baixo* e *Cor Do Fundo*.
- `CameraDoJogador` (`MonoBehaviour`, na `Main Camera` do Mercadinho): campos *Definicao* e *Partida*. O jogador e os limites (`DefinicaoNivel.LimitesDaCamera`) vêm da partida; o tamanho, de `CorpoDoJogador.Tamanho`; e o chefe, da `ApresentacaoDoChefe`, só enquanto `ApresentacaoDoChefe.CameraVaiAteOChefe` for verdadeiro (na luta, ela segue o jogador).
  - Roda no `LateUpdate`, com ordem de execução 100: o jogador já andou, e o chefe já apareceu ou sumiu naquele quadro. No `Start`, vai direto para o lugar.
  - Usa `Time.deltaTime` e acompanha mudanças na proporção da tela.
  - Sem os valores, a partida, o jogador ou o nível, ou com valores inválidos, registra um erro e a câmera fica parada. Sem `CorpoDoJogador`, o zoom não muda. Sem chefe, ela não vai até ele.

**Para ajustar:** mude o asset `Assets/Dados/Camera/Mercadinho` no Inspector. As mudanças valem a partir do próximo Play. Monte a cena de novo (ver "Mercadinho") para a posição inicial e o fundo gravados nela acompanharem: o teste `Mercadinho_CameraLigada_NoInicio_ComOsLimitesDaPlanta` compara os dois. Os limites vêm da planta, não do asset da câmera. Na aba *Game*, escolha uma proporção fixa (ex.: *16:9 Aspect*): em *Free Aspect*, numa aba estreita, aparece menos chão nos lados.

**Decisões técnicas:**
- Sem Cinemachine, que já está entre os pacotes: os limites prontos dele não seguem essa ordem de prioridades, e em C# puro as contas têm testes EditMode. Um deles compara o chão visível com a projeção de uma `Camera` da Unity.
- A inclinação e a lente continuam em 60°: na simulação, trocar a lente quase não reduziu o lado de fora.
- A HUD e as telas são presas à câmera (*Screen Space - Camera*, a 1 m dela): acompanham sem tremer e ficam na frente dos cartazes das paredes, que podem passar por trás delas. Conforme a posição da câmera, a HUD e o cartaz lateral podem cobrir parte de um deles. No Mercadinho, o cronômetro fica mais perto do topo da tela que na Arena. Assim, no começo da partida, ele não cobre nenhum cartaz em 16:9, 16:10 nem 4:3. O cartaz lateral cobre parte da dupla do lado da porta do banheiro em 16:10. Em 16:9, fica encostado nela e, em 4:3, ela está fora da tela.

## Tema e paleta
**Como funciona no jogo:** o mundo é "fofinho" e o personagem é sanguinolento. Os modelos da Kenney (piso, paredes, prateleiras, carrinhos, comidas e produtos) aparecem nas **cores originais**; a carne (o Carniça e o chefe do Mercadinho) fica em **tons escuros e realistas**, com menos brilho, e o contorno é **bordô**. A carne estragada, os cristais de experiência e o anel da investida mantêm as cores de antes.

![O Mercadinho com as cores originais da Kenney, numa captura de antes do mapa atual: piso de madeira no salão e branco no fundo, paredes com faixa verde, gôndolas com produtos amarelos e brancos, o Carniça em vermelho-carne escuro e contorno bordô nas comidas](docs/atualizacoes/mercadinho-tres-ondas.png)

| Cor | Valor | Uso |
|---|---|---|
| Sangue | #5A0F14 | Poças de sangue do chão e manchas nas paredes (materiais `SangueNoChao` e `ManchaDeSangue`) |
| Carne | #8E3B3B | Ícone do Bote na HUD |
| Gosma | #6B7A3A | Ícone do Faro na HUD |
| Contorno | #4A0D14 | Contorno do Carniça e dos itens |
| Tinta da carne | #B06A6A | *Base Color* de `Montrengo_Corpo`, `Chefe_Carne1` e `Chefe_Carne2`, multiplicada pela textura |

- **Mundo:** as cores originais da Kenney, da textura `Textures/colormap.png` de cada kit, sem ajuste.
- **Brilho da carne:** *Smoothness* 0,4 em `Montrengo_Corpo` e `Montrengo_Osso` (multiplica o canal de suavidade do mapa metálico) e 0,2 em `Chefe_Carne1` e `Chefe_Carne2`. O osso não recebe tinta.

**Cartazes de oferta:** a tela de ofertas, o cartaz lateral, a tela de pausa e os cartazes das paredes imitam cartazes de mercado e se destacam do tema sombrio de propósito, como os modelos coloridos do mercado. Por isso, as cores deles ficam em `CoresDoCartaz`, separadas da `PaletaDoTema`. A fonte **Oferta do Dia** só aparece neles; a HUD usa a fonte de sempre.

| Cor do cartaz | Valor | Uso |
|---|---|---|
| Fundo | #FFD21F | Fundo do cartaz e título |
| Vermelho | #D81E1E | Moldura, faixa, "R$", preço e unidade |
| Creme | #FFF3D6 | Fundo da observação |
| Preto | #1A120E | Nome, efeito, sombras e faixa atrás do título |
| Branco | #FFFFFF | Texto da faixa e borda do cartaz selecionado |
| Véus | preto a 35% e a 70% | Cartazes não selecionados (35%) e o jogo atrás da tela (70%) |

Na captura da câmera, as cores aparecem mais escuras que na tabela.

**Implementação:**
- `PaletaDoTema` (classe estática): as cores da primeira tabela. O `HudDaPartida` usa `Carne` e `Gosma` como cores padrão dos ícones, e `Gosma` na barra de experiência.
- `CoresDoCartaz` (classe estática): as cores dos cartazes.
- **Modelos da Kenney:** nenhum dos 230 FBX do `MiniShop` e do `FoodKit` tem material remapeado (*Model Importer*, aba *Materials*, *Remapped Materials*). Todos usam os materiais embutidos no próprio FBX: `colormap`, com a textura do kit, e os vidros (`glass` e `material-glass`). Os testes de `CoresDaKenneyTestes` conferem isso e falham se algum modelo for remapeado. Os modelos do `FurnitureKit` não usam o `colormap` e ficam fora dessa conferência.

**Como mudar o tema:**
1. **Carne:** *Base Color* e *Smoothness* nos materiais da tabela.
2. **Contorno:** campo *Cor* da feature `Contorno` em `Assets/Settings/PC_Renderer` e `Mobile_Renderer`.
3. **Ícones e barra de experiência:** *Cor Da Investida*, *Cor Do Ima* e *Cor Da Experiencia* do `Hud Da Partida` no objeto `Partida` de cada cena.
4. **Cartazes:** as cores de `CoresDoCartaz`, no código.

## Visual do jogador (Carniça)
**Como funciona no jogo:** o jogador é desenhado como um monstro de carne de cerca de 2 m de largura e 1,6 m de altura, com olhos em antenas e a boca virada para a frente. Parado, ele pulsa devagar (±4%, um pulso por segundo). Andando, estica e achata no ritmo do passo (até 10%, um ciclo a cada 0,4 s na velocidade base) e se inclina até 12° na direção do movimento. O efeito de andar cresce com a velocidade e o pulso parado some na mesma proporção. Durante a investida, ele estica 30% para a frente e afina na largura e na altura, mantendo o volume; o esticamento entra e sai suavizado, então chega perto de 30% no fim do avanço e volta ao normal logo depois. A deformação só muda o desenho: colisão, movimento e coleta continuam os da cápsula (`Character Controller` de 2 m de altura e 0,5 m de raio no tamanho 1). As medidas desta seção são as do tamanho 1: no jogo, o objeto `Jogador` inteiro (desenho e cápsula) é escalado pelo tamanho do personagem (ver "Corpo e tamanho").

**Código** (`Assets/Scripts/Animacao/`):
- `CalculadoraDeDeformacao` (C# puro, testada em EditMode): guarda as fases do pulso e do passo e a velocidade suavizada. `Atualizar(velocidadeLocal, deltaTempo, parametros)` recebe a velocidade no referencial do corpo (x para a direita, y para a frente) e devolve uma `PoseDeDeformacao` (multiplicador de escala e rotação de inclinação). `Reiniciar()` volta ao repouso.
  - Intensidade de andar = velocidade suavizada ÷ velocidade de referência, limitada a 1. O pulso parado é multiplicado por `1 - intensidade` e o esticar e achatar por `intensidade`.
  - O pulso parado muda os três eixos por igual. O esticar e achatar preserva o volume: altura × `f`, largura e profundidade × `1/√f`.
  - O passo avança no ritmo da intensidade, então fica mais lento quando o personagem anda devagar e para quando ele para.
  - A inclinação gira o topo para a direção do movimento (`InclinacaoMaxima × intensidade`).
  - A suavização da velocidade é exponencial (`TempoDeResposta`) e não depende da taxa de quadros.
  - Investida: `Atualizar(..., emInvestida)` suaviza um fator de 0 a 1 com o mesmo `TempoDeResposta`. Com `c = 1 + EstiramentoDaInvestida × fator`, a escala é multiplicada por `c` na profundidade (Z local, a frente) e por `1/√c` na largura e na altura.
- `ParametrosDeDeformacao` (struct): os valores acima, validados no construtor (`ArgumentException` fora da faixa).
- `DeformacaoProcedural` (`MonoBehaviour`, no `LateUpdate`): mede a velocidade pela mudança de posição do objeto, no referencial do pai (o `Jogador`), e aplica a pose sobre a escala e a rotação originais. Não depende do `MovimentoDoJogador`: funciona com qualquer forma de movimento e com modificadores de velocidade. Para o esticamento da investida, procura um `InvestidaDoJogador` no pai (opcional; sem ele, não estica). O campo *Estiramento Da Investida* vale 0,3. Os campos podem ser ajustados no Inspector durante o Play.

**Prefab `Assets/Prefabs/VisualMontrengo.prefab`:** a raiz tem a `DeformacaoProcedural` e o pivô na base do corpo, para a deformação não afundar o modelo no chão. O filho `Modelo` é o FBX, com escala 0,429 (maior dimensão de 2 m), centralizado na horizontal e com a base em y = 0. A frente do modelo (a boca) é o +Z do FBX, a mesma frente do `Jogador`.

**Importação do modelo** (`Assets/Terceiros/JoppeMonnens/CronenbergMonster/`):
- FBX com dois materiais: `Material.002` (corpo) e `Bone.002` (dentes), remapeados no *Model Importer* (aba *Materials*) para `Montrengo_Corpo` e `Montrengo_Osso` (URP Lit com *Base Map*, *Normal Map* e *Metallic Map*).
- Texturas com *Max Size* 1024; as `_Normal` como *Normal map*; as `_MetallicSmoothness` sem sRGB. O URP Lit lê a suavidade do alfa do mapa metálico, então os mapas originais Metallic e Roughness foram combinados num só (metálico no RGB, `1 - rugosidade` no alfa). Nos mapas, o corpo é liso (rugosidade média 0,24) e os dentes, foscos (0,9); o *Smoothness* do material reduz esse brilho (ver "Tema e paleta"). Os mapas Displacement do pacote não são usados.

## Contorno
**Como funciona no jogo:** o Carniça e os itens coletáveis (comidas, café, rosquinha, produtos derrubados e carne estragada) têm um contorno bordô fino (#4A0D14, ver "Tema e paleta"), para destacar do Mercadinho. O contorno segue a silhueta de fora do objeto e **aparece através das prateleiras e paredes**: um item ou o Carniça escondido atrás de uma prateleira mostra o contorno por cima dela. O contorno some junto com o desenho (ex.: no pisca-pisca do dano, ou quando o item é coletado). Os cristais de experiência, os carrinhos e o cenário não têm contorno.

A cor, a espessura e o momento do desenho ficam na feature `Contorno` dos renderers `Assets/Settings/PC_Renderer` e `Mobile_Renderer` e podem ser ajustados no Inspector.

**Código** (`Assets/Scripts/Contorno/`, namespace `ColetorDeCristais.Contorno`, e `Assets/Shaders/Contorno.shader`):
- `MedidaDoContorno` (estática, C# pura): `Deslocamento(espessura, largura, altura)` converte a espessura (em pixels numa tela de 1080 de altura) num deslocamento em UV, com o mesmo número de pixels na horizontal e na vertical. Assim, o contorno tem a mesma aparência em qualquer resolução. Valores inválidos dão zero (sem contorno).
- `ListaSemRepeticao<T>` (C# puro): lista que não aceita nulo nem repetido.
- `ContornoDoObjeto` (`MonoBehaviour`): marca o objeto. No `Awake`, guarda os `MeshRenderer` e `SkinnedMeshRenderer` dele e dos filhos; enquanto ligado, fica em `ContornoDoObjeto.Ativos`. `Desenhavel(desenho)` diz se um desenho entra no quadro (ligado e ativo). `PartesDosDesenhos` guarda, para cada desenho, quantas partes entram no contorno: `ContagemDePartes(subMalhas, materiais)` usa o número de submalhas da malha (`MeshFilter.sharedMesh` ou `SkinnedMeshRenderer.sharedMesh`), mesmo com menos ou mais materiais que submalhas; sem malha, uma por material, e no mínimo uma. Está na raiz do prefab `Cristal` (e por isso nas variantes: comidas e produtos), removido na variante `Cristal_Experiencia`, e na raiz do `VisualMontrengo` (o anel da investida, irmão dele no `Jogador`, fica de fora).
- `ContornoRendererFeature` (`ScriptableRendererFeature`): campos *Shader* (`Hidden/ColetorDeCristais/Contorno`), *Cor* (preta por padrão; nos renderers do jogo, bordô #4A0D14), *Espessura* 2 e *Momento* `BeforeRenderingTransparents` (o texto da tela, um Canvas na câmera, fica por cima do contorno). Sem objetos com contorno, não faz nada. Sem o shader (ou sem suporte a ele), registra um aviso uma vez só e não desenha o contorno.
- `PassoDoContorno` (`ScriptableRenderPass`, Render Graph), em duas passadas:
  1. **Máscara:** desenha os desenhos de `ContornoDoObjeto.Ativos` numa textura de um canal (`R8`), em branco e **sem teste de profundidade** (passada 0 do shader), com uma chamada por submalha de cada desenho.
  2. **Composição:** na imagem da câmera, pinta a cor onde há máscara num círculo em volta do pixel (16 direções, no raio cheio e na metade) mas não no próprio pixel (passada 1 do shader, com mistura por alfa para suavizar a borda).
  As câmeras de prévia e de reflexo ficam sem contorno.

**Decisões técnicas:**
- Contorno em tela (máscara + borda), e não por casco invertido (cópia da malha aumentada): os modelos low-poly do Food Kit têm arestas duras, e o casco abriria nas quinas.
- Os objetos são marcados por componente, e não por *Layer* ou *Rendering Layer*: as layers ficam livres para a física, e o contorno não depende de configuração do projeto.
- O assembly `ColetorDeCristais` referencia `Unity.RenderPipelines.Core.Runtime` e `Unity.RenderPipelines.Universal.Runtime` por causa da feature.

**Como foi montado na Editor:**
1. **Renderers:** em `Assets/Settings/PC_Renderer` e `Mobile_Renderer`, *Add Renderer Feature > Contorno Renderer Feature* (nome `Contorno`), com o *Shader* `Hidden/ColetorDeCristais/Contorno`.
2. **Objetos:** `Contorno Do Objeto` na raiz dos prefabs `Cristal` e `VisualMontrengo`; na variante `Cristal_Experiencia`, o componente herdado foi removido (*Remove Component*).

## Cristais coletáveis
**Como funciona no jogo:** os itens coletáveis são comidas (carne crua, peixe, coxa, xícara de café e rosquinha, do Food Kit da Kenney) de cerca de 0,8 m e cristais de experiência (um losango ciano pequeno, com 1/4 do tamanho do prefab base `Cristal`, cerca de 0,2 m de altura), que giram e flutuam. O tamanho menor vale só para o desenho: a área de coleta (o trigger) é a mesma dos outros itens. Ao ser coletado, o item some na hora. São 14 tipos de item, contando os produtos derrubados e a carne estragada (tabela abaixo). Na Arena há 11 itens:
- carne no centro, onde o jogador nasce e por isso é coletada logo no início;
- peixe nos cantos noroeste e sudeste, e coxa nos cantos nordeste e sudoeste, em (±6, ±6);
- café em (0, 6) e rosquinha em (0, -4);
- quatro cristais de experiência, em (±3, 3) e (±2,5, -7).

As posições do café, da rosquinha e dos cristais de experiência são provisórias, para teste. A coleta ainda não tem som. No Mercadinho, a tela de pausa mostra quantos itens de cada tipo foram obtidos; na Arena, a contagem não aparece na tela.

**Efeitos dos itens:** a coluna "Ímã" é o nível de atração do item (ver "Ímã"). "Exp." são os pontos que a coleta dá, só nos mapas com experiência (ver "Experiência e evolução"). Os efeitos valem em todas as cenas, inclusive na Arena.

| Item | Definição | Efeito | Ímã | Exp. |
|---|---|---|---|---|
| Coxa | `Coxa` (`coxa`) | **Velocidade:** +30% por 5 s; quando esse efeito acaba, +0,3 m/s permanente. Pegar outra coxa durante o efeito soma mais 30% e reinicia os 5 s, e os +0,3 m/s de cada coxa entram juntos no fim. Na velocidade base (3,5 m/s): 4,55 m/s por 5 s e depois 3,8 m/s; duas coxas seguidas: 5,6 m/s e depois 4,1 m/s. | Reduzida | 2 |
| Café | `Cafe` (`cafe`) | **Libera a investida** até o fim da partida e dá **1 ricochete**. Cada café a mais dobra os ricochetes: 2, 4, 8... (ver "Investida"). | Nenhuma | 2 |
| Rosquinha | `Rosquinha` (`rosquinha`) | **Libera o ímã** até o fim da partida (ver "Ímã"). Pegar outra rosquinha não muda nada. | Nenhuma | 2 |
| Carne crua | `Carne` (`carne`) | **Tamanho:** +1/6 permanente, sem limite (ver "Corpo e tamanho"). No tamanho inicial (1/3), uma carne leva a 1/2 e duas, a 2/3. | Reduzida | 2 |
| Carne estragada | `CarneEstragada` (`carne-estragada`) | **Tamanho:** +1/12 permanente, metade da carne crua. Não fica no mapa: pode cair do Carniça quando ele leva dano (ver "Corpo e tamanho"). Verde-acinzentada. | Reduzida | 0 |
| Peixe | `Peixe` (`peixe`) | **Velocidade** +0,2 m/s e **recarga da investida** -0,25 s, permanentes. A recarga da barreira de gelo também diminui 0,25 s. | Reduzida | 2 |
| Refrigerante | `Refrigerante` (`refrigerante`) | Permite **carregar a investida** (ver "Investida"). Não fica no mapa: cai das peças do Mercadinho. | Reduzida | 2 |
| Pão | `Pao` (`pao`) | **Tamanho:** +1/8 permanente. Cai das bancadas de pães do Mercadinho. | Reduzida | 2 |
| Lata, garrafa, biscoito | `Lata`, `Garrafa`, `Biscoito` | Sem efeito próprio; dão experiência. Não ficam no mapa: caem das peças do Mercadinho (ver "Mercadinho"). | Reduzida | 2 |
| Tomate, picolé | `Tomate` (`tomate`), `Picole` (`picole`) | Sem efeito próprio; dão experiência. Caem das verduras e dos freezers do Mercadinho (ver "Mercadinho"). | Reduzida | 2 |
| Cristal de experiência | `Experiencia` (`experiencia`) | Sem efeito próprio; dá experiência. | Completa | 1 |

Os valores da coxa ficam no asset `Assets/Dados/Cristais/Efeitos/VelocidadeCoxa` e podem ser ajustados no Inspector.

**Visuais por Prefab Variant:** cada comida é uma *Prefab Variant* de `Cristal` (`Comida_Carne`, `Comida_Peixe`, `Comida_Coxa`). A variante herda tudo do prefab base: trigger, `CristalColetavel` e `GiroEFlutuacao`. Ela troca a *Definicao* (`CristalBase` no prefab base) pela do item, como `Carne` ou `Peixe`, e muda o visual: em `Visual`, *Scale* (1, 1, 1), a `Gema` desativada e um filho `Comida` com o modelo, escalado para que a maior dimensão tenha 0,8 m e centralizado no `Visual`. Mudanças de lógica no prefab base valem para todas as comidas. Para criar uma variante na Editor, clique com o botão direito em `Cristal.prefab` e escolha *Create > Prefab Variant*. Depois, edite o `Visual` da variante.

**Código** (`Assets/Scripts/Cristais/`):

*Lógica pura* (testada em EditMode):
- `EstadoDeColeta`: a regra de coleta. Só um coletor válido coleta, e só uma vez, mesmo que a física avise duas entradas no trigger no mesmo quadro.
- `ContadorDeColeta`: total de cristais coletados e quantidade por tipo (identificador da definição). Tem `Zerar()`.
- `CalculadoraDeFlutuacao`: altura (senoide) e ângulo de giro em função do tempo.
- `TrajetoriaDeQueda` (estática): `Posicao(inicio, fim, alturaDoArco, duracao, tempo)` e `Terminou(duracao, tempo)`. Com `u = tempo / duração` (de 0 a 1), anda em linha reta no chão e, na altura, soma um arco `4 × alturaDoArco × u × (1 − u)` à linha reta entre o início e o fim.

*Dados:*
- `DefinicaoCristal` (ScriptableObject): `Identificador` (único e estável, usado na contagem), `NomeExibicao`, uma lista de `Efeitos`, `AtracaoDoIma` (`Completa`, o padrão, `Reduzida` ou `Nenhuma`), `Experiencia` (pontos por coleta; 0 por padrão) e `Cartaz` (a `OpcaoDeEvolucao` que explica o item, opcional; ver "Avisos de itens e pausa"). Os 15 itens têm cartaz, e o `CristalBase`, não.
- `EfeitoDeCristal` (ScriptableObject abstrato): **ponto de extensão** para os efeitos (velocidade, ímã, investida). Cada efeito é uma subclasse com `Aplicar(ColetorDoJogador coletor)`, criada como asset e colocada na lista de `Efeitos` de uma definição ou de uma `OpcaoDeEvolucao` (oferta). `PodeSerOferecido(coletor)` diz se uma oferta com o efeito pode aparecer agora (`true` por padrão) e não muda a coleta no chão. A lista da `CristalBase` está vazia.
- `EfeitoDeVelocidade` (`EfeitoDeCristal`, menu *Create > Coletor de Cristais > Efeitos > Velocidade*): campos da parte temporária (*Tipo Temporario*, *Valor Temporario*, *Duracao*, *Grupo*) e da permanente (*Tipo Permanente*, *Valor Permanente*, *Momento*). Monta um `BonusDeAtributo` e o aplica em `MovimentoDoJogador.Velocidade` do jogador que coletou, com o próprio asset como origem. Escreve a nova velocidade no Console. Sem `MovimentoDoJogador` no coletor, registra um erro e não aplica nada. Valores inválidos no asset (ex.: parte temporária sem grupo) geram um aviso no Inspector (`OnValidate`) e, na coleta, um erro no Console, sem aplicar o efeito. `AplicarEm(atributo)` aplica o bônus num atributo qualquer e devolve se aplicou.
- `EfeitoLiberarInvestida` (`EfeitoDeCristal`, menu *Create > Coletor de Cristais > Efeitos > Liberar Investida*): chama `InvestidaDoJogador.Liberar()` no jogador que coletou e escreve "investida liberada" no Console. Sem `InvestidaDoJogador` no coletor, registra um erro e não faz nada.
- `EfeitoLiberarIma` (`EfeitoDeCristal`, menu *Create > Coletor de Cristais > Efeitos > Liberar Ímã*): o mesmo para o ímã, com `ImaDoJogador.Liberar()` ("ímã liberado" no Console). Só pode ser oferecido com o ímã bloqueado.
- **Outros efeitos** (menu *Create > Coletor de Cristais > Efeitos*). Sem o componente de que precisam, registram um erro e não fazem nada.
  - `EfeitoDeRicochete` (*Ricochete*): a primeira aplicação dá 1 ricochete; cada uma das seguintes dobra o total.
  - `EfeitoDeCarga` (*Carga da Investida*): soma 1 item de carga.
  - `EfeitoNaRecarga` (*Recarga*): soma *Segundos* (negativos) à recarga da investida e, se houver `BarreiraDoJogador`, à da barreira. Com *Sair Da Oferta No Minimo*, deixa de ser oferecido quando a recarga da investida chega ao mínimo.
  - `EfeitoNaDuracaoDaInvestida` (*Duração da Investida*): soma um modificador à duração; a distância acompanha.
  - `EfeitoNoAlcanceDoIma` (*Alcance do Ímã*): soma *Metros* ao raio da atração reduzida. Só pode ser oferecido com o ímã liberado.
  - `EfeitoDeBarreira` (*Barreira*): soma 1 bloqueio à barreira de gelo. A partir do segundo, também aumenta o raio dela em *Aumento Do Raio* (1/3 da base).

*Componentes* (finos):
- `CristalColetavel`: no `OnTriggerEnter` e no `OnTriggerStay`, procura um `ColetorDoJogador` em quem encosta. Se a regra deixar (coletor ligado e item ainda não coletado), registra a coleta e destrói o cristal. O `OnTriggerStay` cobre o item que já encostava no jogador quando a coleta estava desligada: ele é coletado assim que ela volta. `CristalColetavel.Ativos` lista os cristais ativos na cena (cada um entra no `OnEnable` e sai no `OnDisable`); o ímã usa essa lista.
- `ColetorDoJogador` (no `Jogador`): guarda o `ContadorDeColeta` (`Contador`), escreve "Cristal coletado: …" no Console, dá a `Experiencia` da definição ao `ExperienciaDoJogador` (se houver; sem ele, como na Arena, a coleta funciona igual) e aplica os efeitos da definição, em ordem. As ofertas usam só `AplicarEfeitos(efeitos)`, que não conta como coleta nem dá experiência. Se um efeito lançar exceção, ela vai para o Console (`Debug.LogException`) e os outros efeitos são aplicados mesmo assim: a coleta é contada e o item some. No fim, o evento `Coletado` avisa qual item foi coletado; um erro em quem escuta vai para o Console e não interrompe a coleta. É por ele que outras partes do jogo (ex.: interface) leem a contagem.
- `GiroEFlutuacao`: anima um objeto, por padrão a 90°/s, 0,15 m de amplitude e período de 2 s.
- `QuedaDoItem`: anima a queda de um item recém-criado pela `TrajetoriaDeQueda`. `QuedaDoItem.Derrubar(item, inicio, fim, duracao, alturaDoArco)` adiciona o componente, que desliga o `Collider` e o `CristalColetavel` do item durante a queda (ele não é coletado nem puxado pelo ímã e sai de `CristalColetavel.Ativos`), os religa ao chegar e se remove. Se o item inteiro for destruído no meio da queda (ex.: a cena recarrega), eles não são religados, para o item não voltar a `CristalColetavel.Ativos` já sendo destruído. O giro do visual continua durante a queda. `Caindo` lista as quedas de agora, cada uma com o `Destino` do item (onde ele vai parar), e `EmQueda` é a quantidade delas. A queda sai da lista quando o item chega ou é destruído. Usado nos produtos derrubados e na carne estragada.

**Decisões técnicas:**
- O jogador é reconhecido pelo componente `ColetorDoJogador`, não pela tag. Assim, só quem tem o componente coleta.
- O trigger fica na raiz do prefab e a animação fica no filho `Visual`. Assim o trigger não se mexe com a flutuação.
- O `CharacterController` do jogador dispara `OnTriggerEnter` sem precisar de `Rigidbody`.
- Por enquanto todos os cristais giram em sincronia, porque a animação usa o mesmo `Time.time` para todos.

**Como foi montado na Editor** (para reproduzir):
1. **ScriptableObject (definição):** na janela Project, clique com o botão direito em `Assets/Dados/Cristais` e escolha *Create > Coletor de Cristais > Definição de Cristal*. Isso cria um asset de dados (não é um objeto da cena). No Inspector, preencha *Identificador* (`cristal-base`) e *Nome Exibicao* (`Cristal Base`). Os cristais apontam para esse asset, então mudar o asset muda todos.
2. **Material:** `Assets/Materiais/Cristal` (URP Lit), *Base Map* ciano (0,1; 0,9; 1), *Smoothness* 0,85, *Emission* ligada com a mesma cor a 60%.
3. **Prefab:**
   - Crie um GameObject vazio `Cristal` e adicione:
     - `Sphere Collider` com *Is Trigger* marcado e *Radius* 0,5. Um *trigger* não bloqueia ninguém: ele só avisa (`OnTriggerEnter`) quando outro collider entra.
     - `Cristal Coletavel`, com o campo *Definicao* apontando para `CristalBase`.
   - Filho `Visual` (vazio), com *Scale* (1; 1,35; 1) para esticar na vertical, e o componente `Giro E Flutuacao`.
   - Filho de `Visual`: `Gema`, um cubo com *Rotation* (45; 0; 35,264), que deixa o cubo apoiado numa ponta, como um losango. *Scale* 0,5 e material `Cristal`. Remova o `Box Collider`: quem detecta o jogador é só o trigger da raiz.
   - Arraste `Cristal` da Hierarchy para `Assets/Prefabs` para virar prefab. Depois edite pelo prefab (dois cliques nele): as instâncias na cena recebem as mudanças.
4. **Jogador:** adicione o componente `Coletor Do Jogador` ao `Jogador`.
5. **Cena:** um GameObject vazio `Cristais` com 5 instâncias do prefab (arraste de `Assets/Prefabs` para a cena), em y = 0,8: centro (0; 0,8; 0) e cantos (±6; 0,8; ±6).

6. **Coxa com velocidade:** em `Assets/Dados/Cristais/Efeitos`, *Create > Coletor de Cristais > Efeitos > Velocidade* (`VelocidadeCoxa`): *Tipo Temporario* `PercentualAditivo`, *Valor Temporario* 0,3, *Duracao* 5, *Grupo* `coxa-velocidade`, *Tipo Permanente* `Plano`, *Valor Permanente* 0,3, *Momento* `AoFimDoTemporario`. Crie a definição `Assets/Dados/Cristais/Coxa` (*Identificador* `coxa`, *Nome Exibicao* `Coxa`) com `VelocidadeCoxa` na lista de *Efeitos*. Na variante `Comida_Coxa`, aponte o *Definicao* do `Cristal Coletavel` para `Coxa`.

Ao apertar Play, o item do centro é coletado logo de cara e o Console mostra "Cristal coletado: Cristal Base (cristal-base). Total: 1.". Ande até os outros para coletá-los. Ao pegar uma coxa, o Console mostra "VelocidadeCoxa: velocidade agora 4,55 m/s.".

7. **Café que libera a investida:** em `Assets/Dados/Cristais/Efeitos`, *Create > Coletor de Cristais > Efeitos > Liberar Investida* (`LiberarInvestida`, sem campos). Crie a definição `Assets/Dados/Cristais/Cafe` (*Identificador* `cafe`, *Nome Exibicao* `Café`) com `LiberarInvestida` na lista de *Efeitos*. Crie a variante `Comida_Cafe` como as outras comidas, com o modelo `cup-coffee` do Food Kit, e aponte o *Definicao* para `Cafe`. Na cena, coloque uma instância em `Cristais`, na posição (0; 0,8; 6).
8. **Rosquinha que libera o ímã:** como o café, com o efeito `LiberarIma` (*Create > Coletor de Cristais > Efeitos > Liberar Ímã*), a definição `Rosquinha` (*Identificador* `rosquinha`, *Nome Exibicao* `Rosquinha`, *Atracao Do Ima* `Nenhuma`), a variante `Comida_Rosquinha` com o modelo `donut` e uma instância em (0; 0,8; -4).
9. **Cristais de experiência:** a definição `Assets/Dados/Cristais/Experiencia` (*Identificador* `experiencia`, *Nome Exibicao* `Cristal de Experiência`, sem efeitos, *Atracao Do Ima* `Completa`). Crie a variante `Cristal_Experiencia` de `Cristal` (*Create > Prefab Variant*): *Definicao* `Experiencia` e, em `Visual`, *Scale* (0,25; 0,3375; 0,25), 1/4 da escala do base. A `Gema` e o trigger ficam como no base. Na cena, quatro instâncias da variante em `Cristais` (`Cristal_Experiencia_1` a `4`), em (-2,5; 0,8; -7), (2,5; 0,8; -7), (-3; 0,8; 3) e (3; 0,8; 3).
10. **Níveis de atração:** em `CristalBase`, `Peixe` e `Coxa`, *Atracao Do Ima* `Reduzida`; em `Cafe`, `Nenhuma`.
11. **Pão, tomate e picolé:** as definições `Pao`, `Tomate` e `Picole` (identificadores `pao`, `tomate` e `picole`, *Atracao Do Ima* `Reduzida`) e as variantes `Produto_Pao`, `Produto_Tomate` e `Produto_Picole`, como os outros produtos, com os modelos `loaf` (×1,38), `tomato` (×4,71) e `popsicle` (×1,63) do Food Kit.
12. **Peixe:** a definição `Peixe` (*Identificador* `peixe`, *Nome Exibicao* `Peixe`, *Atracao Do Ima* `Reduzida`), com os efeitos `VelocidadePeixe` e `RecargaPeixe`; `Comida_Peixe` aponta para ela.
13. **Efeitos e experiência dos outros itens:** `RicocheteCafe` no `Cafe`, depois do `LiberarInvestida`; `CargaRefrigerante` no `Refrigerante`; `EfeitoTamanhoPao` (+1/8) no `Pao`. *Experiencia* 1 em `Experiencia`, 0 em `CarneEstragada` e `CristalBase` e 2 em todas as outras definições.

## Corpo e tamanho
**Como funciona no jogo:** o Carniça tem um **tamanho**, que multiplica a escala do modelo (1 = o modelo original, cerca de 2 m de largura). Ele começa a partida com **1/3** (cerca de 0,67 m) e cada **carne crua** soma **+1/6**, sem limite. O **pão** soma **+1/8**. O **bacon**, que só existe nas ofertas, soma **+1/3**, mas tira 20% da velocidade. O desenho e a colisão crescem juntos e os pés continuam no chão. O tamanho, sozinho, não muda a velocidade, a investida nem o ímã. Por isso, ele não muda a distância do Bote. O bacon diminui essa distância porque também tira velocidade.

| Carnes coletadas | Tamanho | Largura (cerca de) |
|---|---|---|
| 0 | 1/3 | 0,67 m |
| 1 | 1/2 | 1 m |
| 2 | 2/3 | 1,33 m |
| 4 | 1 | 2 m |

**Dano:** a batida de um obstáculo (por enquanto, o carrinho do Mercadinho) tira **1/6** do tamanho, joga o Carniça **3 m para trás** (na direção em que o obstáculo anda, rápido no começo e desacelerando, em 0,25 s; as paredes e prateleiras seguram) e o deixa **1 s invulnerável**, piscando (10 vezes por segundo). Se o tamanho ficar **abaixo de 1/16**, é derrota. Começando com 1/3, sem carne, a segunda batida derrota; com a carne do início (1/2), a terceira. Fora de uma onda, o tranco para e o Carniça para de piscar.

**Carne estragada:** cada batida que não derrota tem **33%** de chance de derrubar uma **carne estragada** no ponto da batida. Se o ponto estiver num vão ou numa área sem itens novos do nível, não cai nada (ali ela poderia ficar fora de alcance). Ela sobe 0,6 m e cai no chão em 0,4 s, enquanto o Carniça é jogado para longe, e só pode ser coletada no chão. Coletá-la soma **+1/12** (metade do dano), recuperando parte do que foi perdido.

**Barreira de gelo:** cada **sorvete** (só nas ofertas) soma 1 **bloqueio**, que já chega pronto.
- **Batida bloqueada:** gasta 1 bloqueio. O Carniça não encolhe, não é jogado para trás, não derruba carne estragada e fica 1 s invulnerável. O carrinho continua empurrando. Num nível com vão (hoje, nenhum tem), a barreira não protege da queda.
- **Recarga:** volta 1 bloqueio por vez, a cada 20 s, até o total. A pimenta e o peixe tiram dela os mesmos segundos que tiram da recarga da investida (mínimo de 0,5 s). Uma recarga em andamento não muda, e fora das ondas ela para.
- **Lentidão:** com pelo menos 1 bloqueio pronto, os carrinhos a até **2 m** andam 50% mais devagar (o faxineiro também: ver "Faxineiro"). A distância vai do centro do Carniça até a base do carrinho, e o raio não muda com o tamanho do Carniça. Cada sorvete a mais aumenta o raio em 1/3 da base: 2,67 m, 3,33 m...
- **Anel:** um anel azul-claro no chão mostra o raio da lentidão enquanto há um bloqueio pronto. A HUD não mostra quantos bloqueios há.

Os valores da barreira ficam no asset `Assets/Dados/Corpo/Barreira`. Os outros ficam no asset `Assets/Dados/Corpo/Corpo` (*Tamanho Inicial*, *Tamanho Minimo*, *Dano Da Batida*, *Distancia Do Tranco*, *Duracao Do Tranco*, *Tempo De Invulnerabilidade*, *Piscadas Por Segundo* e os da carne estragada) e nos efeitos `EfeitoTamanho`, `EfeitoTamanhoEstragado`, `EfeitoTamanhoPao` e `EfeitoTamanhoBacon` (*Valor*), em `Assets/Dados/Cristais/Efeitos/`. Todos podem ser ajustados no Inspector.

**Código** (`Assets/Scripts/Corpo/`):
- `RegraDeTamanho` (estática, C# pura): `AlturaDoCentro(alturaNaEscalaUm, tamanho)` (o corpo escala a partir do centro, então a altura do centro que mantém os pés no chão é proporcional ao tamanho), `Derrotado(tamanho, minimo)` (abaixo do mínimo; igual não conta) e `AlturaDosPes(posicaoY, centroY, altura, escalaY)` (a base da cápsula de um `CharacterController` no mundo, contando a escala).
- `Tranco` (C# puro): `Iniciar(direcao, distancia, duracao)`, `Atualizar(deltaTempo)` (o deslocamento do quadro), `EmAndamento` e `Cancelar()`. A fração percorrida é `1 − (1 − t/duração)²`, calculada pelo tempo acumulado em `double`, então o total é exatamente a distância em qualquer taxa de quadros.
- `Invulnerabilidade` (C# pura): `Iniciar(duracao)`, `Atualizar(deltaTempo)`, `Ativa`, `Encerrar()` e `Visivel(piscadasPorSegundo)` (alterna a cada meio ciclo, começando visível).
- `DanoNoCorpo` (C# puro): `ReceberBatida(tamanho, direcao, parametros)` devolve um `ResultadoDaBatida` (`Ignorada` se invulnerável, `Bloqueada`, `Dano` ou `Derrota`). A função opcional `tentarBloquear` só é chamada fora da invulnerabilidade, então uma batida ignorada não gasta bloqueios. Se ela bloquear, só começa a invulnerabilidade. Sem bloqueio, soma um modificador `Plano` permanente de −dano no tamanho, começa o tranco e a invulnerabilidade. `Atualizar(deltaTempo)` e `Interromper()`.
- `ParametrosDeDano` (struct): dano, tamanho mínimo, distância e duração do tranco e tempo de invulnerabilidade, validados no construtor (`ArgumentException`). `ComDanoETranco(dano, distanciaDoTranco)` devolve uma cópia com outro dano e outro tranco (a batida fraca do faxineiro).
- `DefinicaoCorpo` (ScriptableObject, menu *Create > Coletor de Cristais > Definição de Corpo*): *Tamanho Inicial* 1/3, *Tamanho Minimo* 1/16, *Dano Da Batida* 1/6, *Distancia Do Tranco* 3, *Duracao Do Tranco* 0,25, *Tempo De Invulnerabilidade* 1, *Piscadas Por Segundo* 10, *Chance De Carne Estragada* 0,33, *Prefab Da Carne Estragada* (`Comida_CarneEstragada`), *Altura Da Carne Estragada* 0,8, *Duracao Da Queda Da Carne Estragada* 0,4 e *Altura Do Arco Da Carne Estragada* 0,6.
- `SorteioDeDrop` (estático, C# puro): `Sorteou(chance, sorteio)` diz se um item cai, com um número sorteado de 0 a 1 (cai quando é menor que a chance, limitada de 0 a 1). `LocalPermitido(ponto, zonasProibidas)` diz se o item pode cair no ponto (fora de todas as zonas válidas; sem zonas, em qualquer lugar).
- `CorpoDoJogador` (`MonoBehaviour`, no `Jogador` das duas cenas): `Tamanho` é um `Atributo` (base = *Tamanho Inicial*, mínimo 0); itens aplicam modificadores nele. No `LateUpdate`, quando o valor muda, aplica a escala no objeto `Jogador` inteiro e ajusta a altura do centro (lida no `Awake`: y = 1 no tamanho 1). Como o `CharacterController` escala junto, a colisão acompanha o desenho. A altura só é ajustada quando o tamanho muda, para não brigar com a descida da queda num vão. A escala aplicada nunca fica abaixo de 0,01, porque a escala zero quebraria o `CharacterController`. `ReceberBatida(direcao)` passa a batida ao `DanoNoCorpo` e, na derrota, chama `ControladorDaPartida.DerrotarJogador()` (campo *Partida*); com dano e sem derrota, sorteia a carne estragada. `ReceberBatida(direcao, dano, distanciaDoTranco)` faz o mesmo com outro dano e outro tranco (a batida fraca do faxineiro); com valores inválidos, registra um erro e ignora a batida. Toda batida que não é ignorada, mesmo bloqueada, cancela a carga da investida. `DerrubarCarneEstragada()` (pública para testes pela CLI) instancia o prefab na posição do personagem, dentro do *Grupo De Itens* (`Cristais`), e o faz subir e cair com o `QuedaDoItem`; devolve nulo, sem criar nada, se o ponto estiver nas `ZonasSemItensNovos` do nível da *Partida* (`ControladorDaPartida.Nivel`: os vãos e as áreas sem itens). No `Update`, aplica o tranco com `CharacterController.Move` e pisca os `Renderer`s que já apareciam. `Invulneravel` e `EmTranco` dizem o estado. O `ControladorDaPartida` desliga o componente fora das ondas, e o `OnDisable` interrompe o tranco e deixa o personagem visível.
- `EfeitoDeTamanho` (`EfeitoDeCristal`, em `Assets/Scripts/Cristais/`, menu *Create > Coletor de Cristais > Efeitos > Tamanho*): soma um modificador `Plano` permanente de *Valor* (+1/6 na carne, +1/12 na carne estragada, +1/8 no pão e +1/3 no bacon) no `Tamanho` do `CorpoDoJogador` de quem recebe o efeito. Sem `CorpoDoJogador`, registra um erro.
- `BarreiraDeGelo` (C# pura): `Total`, `Prontos`, `RecargaRestante`, `Ativa`, `DefinirTotal(total)`, `TentarBloquear(recarga)` e `Atualizar(deltaTempo, recarga)`. Um bloqueio gasto durante uma recarga não a reinicia. O tempo que sobra num quadro já conta para o próximo bloqueio.
- `DefinicaoBarreira` (ScriptableObject, menu *Create > Coletor de Cristais > Definição de Barreira*): *Recarga* 20, *Recarga Minima* 0,5, *Raio* 2, *Lentidao* 0,5, *Material Do Anel* (`AnelBarreira`), *Largura Do Anel* 0,12 e *Altura Do Anel* 0,03.
- `BarreiraDoJogador` (`MonoBehaviour`, opcional, no `Jogador` do Mercadinho): `Bloqueios`, `Recarga` e `Raio` são `Atributo`s. `TentarBloquear()` é usado pelo `CorpoDoJogador`, e `FatorDeVelocidade(distancia)`, pelos carrinhos. O anel é criado por código com a `MalhaDeAnel`, fora da hierarquia do personagem, para não crescer nem piscar com ele. O `ControladorDaPartida` desliga o componente fora das ondas.

**Decisões técnicas:**
- A recarga mínima da barreira (0,5 s) é um limite técnico.
- O tamanho escala o objeto `Jogador` inteiro, e não só o visual, para a colisão e a coleta acompanharem o que se vê.
- A "pele" (*Skin Width*) do `CharacterController` não escala. Por isso o personagem fica 0,08 m acima do chão em qualquer tamanho, como já acontecia no tamanho 1.
- O *Step Offset* do `CharacterController` (0,3) também não escala. A Unity recusa **criar** a cápsula quando ele passa da altura dela com a escala (2 × tamanho), ou seja, abaixo do tamanho 0,15. Uma cápsula já criada que encolhe continua funcionando, e o jogo não desliga o `CharacterController` nem o objeto `Jogador`. Abaixo de 0,15, desligar e religar qualquer um dos dois trava o personagem, com os erros `Step Offset must be less or equal to <scaled Height> + <scaled Radius> * 2` e `CharacterController.Move called on inactive controller`. Para posicioná-lo por código (ex.: em testes pela CLI), mude o `transform.position` e chame `Physics.SyncTransforms()`, sem desligar o `CharacterController`.


## Investida
**Como funciona no jogo:** a investida é a primeira habilidade ativa. Ela começa bloqueada e é liberada ao pegar o café. Com o botão (Espaço ou gatilho direito), o personagem avança rápido em linha reta e ricocheteia no que bater:
- **Velocidade:** 5 × a velocidade de movimento do momento, **durante 0,25 s**. Os bônus de velocidade (ex.: a coxa) aumentam a investida.
- **Distância:** `5 × velocidade × 0,25 s`. Na velocidade base de 3,5 m/s, **4,375 m**. Com a coxa ativa (4,55 m/s), 5,69 m; depois do fim do efeito da coxa (3,8 m/s), 4,75 m. Cada chocolate (só nas ofertas) soma 10% do valor base à duração e, com isso, à distância: 4,81 m, 5,25 m...
- **Direção:** a do controle no momento do botão; sem direção no controle, para onde o personagem está virado. O personagem vira na hora para a direção da investida, que só muda num ricochete.
- **Ricochete:** o primeiro café dá 1 ricochete por investida, e cada café a mais, do chão ou das ofertas, dobra: 2, 4, 8... A investida ricocheteia em paredes, peças do mercado e carrinhos, na direção de um espelho.
  - **Parede ensanguentada:** num ponto de parede ou de móvel com uma mancha de sangue que já existia quando o Bote começou, o ricochete é grátis: não gasta ricochete, vale mesmo sem nenhum sobrando e não recomeça a distância (ver "Sangue").
  - **Distância:** cada ricochete recomeça a distância inteira, sem mexer na recarga. Se todos acontecerem, na velocidade base e sem outros bônus, são no máximo 8,75 m com 1 ricochete, 13,1 m com 2, 21,9 m com 4 e 39,4 m com 8.
  - **Raspar numa parede:** com menos de cerca de 6° em relação a ela, o personagem desliza sem gastar um ricochete.
  - **Sem ricochetes sobrando:** a investida para na parede, sem atravessar, ou desliza por ela. Ela usa a mesma física do andar (`CharacterController`).
  - **Carrinhos:** depois de ricochetear num carrinho, a investida não leva a batida dele. Quando ela termina, o carrinho volta a bater normalmente.
  - **Vão (hoje, nenhum nível tem):** a regra não muda. O personagem só cai se a investida **terminar** sobre o vão.
- **Carga:** com pelo menos um refrigerante, segurar o botão carrega a investida, e soltar dispara.
  - **Parado:** durante a carga, o personagem não anda, só gira. No sangue, ele desliza até parar (ver "Sangue").
  - **Bônus:** cresce de 0 até `1 - 1/(1 + refrigerantes)` em 1 s: +50% com um refrigerante, +67% com dois e +75% com três. Na velocidade base, sem outros bônus, são 6,56 m, 7,29 m e 7,66 m. A carga cheia continua no máximo até soltar o botão.
  - **Conta:** a carga multiplica a distância já com o chocolate, e cada ricochete recomeça a distância com a carga.
  - **Batidas:** uma batida cancela a carga sem gastar a recarga, mesmo se a barreira de gelo a bloquear. Uma batida ignorada pela invulnerabilidade não cancela.
  - **Escolha de oferta:** se o botão continuar apertado até o fim dela, a carga continua. Se for solto antes, a carga é descartada sem gastar a recarga.
  - Ainda não há efeito visual da carga.
- **Dano (só em inimigos com vida; hoje, nenhuma cena tem):** `raiz(tamanho ÷ 1/3) × (velocidade ÷ 3,5) × (1 + bônus da carga)`, sem limite. No tamanho e na velocidade iniciais, sem carga, o dano é **1**.
  - **Velocidade:** a de movimento, com todos os bônus e sem o multiplicador de 5 da investida. Valem a velocidade do início da investida e o tamanho do momento do acerto.
  - **Carga:** usa o mesmo bônus da distância. Com a carga cheia, o dano inicial vai a 1,5, 1,67 e 1,75 com um, dois e três refrigerantes. Com carga parcial, o bônus é proporcional.
  - **Acertos para derrubar um alvo com vida 1 / vida 3, sem carga** (4,55 m/s é com a coxa ativa, e 7 m/s, o dobro da velocidade base):

    | Tamanho | 3,5 m/s | 4,55 m/s | 7 m/s |
    |---|---|---|---|
    | 1/12 | 2 / 6 | 2 / 5 | 1 / 3 |
    | 1/6 | 2 / 5 | 2 / 4 | 1 / 3 |
    | 1/3 (inicial) | 1 / 3 | 1 / 3 | 1 / 2 |
    | 1/2 | 1 / 3 | 1 / 2 | 1 / 2 |
    | 1 | 1 / 2 | 1 / 2 | 1 / 1 |
    | 2 | 1 / 2 | 1 / 1 | 1 / 1 |

- **Acertos em inimigos:** vale qualquer contato em que a investida vá contra o inimigo, mesmo de raspão. Se ela for paralela a ele ou estiver se afastando, o contato não conta.
  - **O acerto mata:** a investida atravessa o inimigo, sem gastar ricochete, mudar de direção nem recomeçar a distância. Ela pode matar vários no caminho. Se o inimigo morto continuar na cena, o personagem deixa de colidir com ele, também ao andar. Assim, não é empurrado se a investida acabar dentro dele.
  - **O inimigo sobrevive:** a investida gasta um ricochete, vai na direção de um espelho e recomeça a distância. Sem ricochetes sobrando, o acerto vale, e o inimigo a segura como uma parede: de frente, ela para; de lado, desliza.
  - **Limite por inimigo:** depois de um acerto, só um novo ricochete (numa parede, peça, carrinho ou inimigo) libera outro no mesmo inimigo. Os anteriores não se acumulam, então continuar encostado nele não causa mais dano. Com N ricochetes, são no máximo **N + 1** acertos em cada inimigo, se a investida o alcançar de novo. Como ricochetear no inimigo também gasta, um inimigo parado que sobrevive, com uma parede devolvendo a investida, leva 1, 2, 3 e 5 acertos com 1, 2, 4 e 8 ricochetes.
  - **Sem acerto liberado ou com o dano ignorado:** o inimigo vale como uma parede, inclusive no raspão (menos de cerca de 6°). Ele não leva dano. Se houver ricochetes, a investida gasta um, e isso libera o próximo acerto.
- **Recarga:** 5 s, contados **desde o início** da investida. A pimenta (só nas ofertas) tira 0,5 s e o peixe, 0,25 s, até o mínimo de 0,5 s. Uma recarga em andamento não muda. Durante a recarga, o botão não faz nada. Com o centro do Carniça no sangue do chão, a recarga passa 4× mais rápido (ver "Sangue").
- Durante o avanço, o movimento normal fica suspenso. Os efeitos temporários (ex.: os 5 s da coxa) continuam contando.
- **Anel da investida:** um anel ciano fino no chão, em volta do Carniça, aparece quando a investida está pronta. Ele some com a investida bloqueada (antes do café), durante o avanço e na recarga, e fora das ondas. No momento em que ela fica pronta (ao pegar o café e no fim de cada recarga), o anel dá um pulso: cresce até 1,3× e volta em 0,3 s. O anel acompanha o tamanho do Carniça (raio de 1 a 1,2 m na escala 1).

Os valores ficam no asset `Assets/Dados/Habilidades/Investida` e podem ser ajustados no Inspector. Os do anel ficam no componente `Indicador Da Investida`, no objeto `Jogador/AnelDaInvestida`.

**Código** (`Assets/Scripts/Habilidades/`):
- `ParametrosDeInvestida` (struct, C# puro): `MultiplicadorDeVelocidade` (> 0), `Duracao` (> 0) e `Recarga` (≥ 0), validados no construtor (`ArgumentException`). `Distancia(velocidadeDeMovimento)` = velocidade × multiplicador × duração (velocidade negativa conta como zero).
- `ParametrosDeDanoDaInvestida` (struct, C# puro): `DanoDeReferencia`, `TamanhoDeReferencia` e `VelocidadeDeReferencia`, finitos e maiores que zero (senão, `ArgumentException`). `Calcular(tamanho, velocidadeDeMovimento, bonusDaCarga)` devolve o dano de um acerto. Valores negativos contam como zero, e valores não finitos geram `ArgumentException`. A conta é feita em `double`, e o resultado é sempre finito (no máximo, o maior `float`).
- `Investida` (C# puro, testada em EditMode): o estado da habilidade.
  - `Liberar()`, `Liberada`, `EmAndamento`, `RecargaRestante`, `RecargaTotal` (a recarga da última investida, zero antes da primeira; usada pela HUD), `Pronta` e `Velocidade` (zero fora de uma investida).
  - `TentarIniciar(direcao, velocidadeDeMovimento, parametros)`: só começa se estiver pronta, com direção horizontal e velocidade maior que zero. Assim, um personagem parado por um modificador não gasta a recarga. A direção é achatada no chão (y ignorado) e normalizada. A velocidade fica fixa até o fim.
  - `Atualizar(deltaTempo, ritmoDaRecarga = 1)`: avança a investida e a recarga e devolve o deslocamento do quadro. O último quadro usa só o tempo que faltava, então a distância total é exata, em qualquer taxa de quadros. A recarga passa `deltaTempo × ritmoDaRecarga`; o avanço sempre usa o tempo normal. Tempo ou ritmo negativos ou não finitos geram `ArgumentException`.
  - `TentarRicochetear(normal, gratis)`: reflete a direção no plano do chão, recomeça a duração e gasta um ricochete (`RicochetesRestantes`, definido em `TentarIniciar`). Com `gratis` (falso por padrão), só reflete: vale mesmo sem ricochetes sobrando, não gasta, não conta em `RicochetesUsados` e não recomeça a duração. Também vale para a batida do último trecho. Recusa superfícies quase horizontais, batidas de raspão (menos de cerca de 6°) e movimentos que se afastam da superfície.
  - `TentarRicochetearNoAcerto(normal)`: a versão para um inimigo que levou um acerto e sobreviveu. Também vale de raspão e em superfícies quase horizontais. `VaiContra(normal)` diz se a investida vai contra uma superfície, em qualquer ângulo, e só usa a parte horizontal da normal. O limite de menos de 0,1° só separa quem vai contra a superfície de quem anda paralelo a ela.
  - `PodeBater` (durante a investida e no último trecho dela) e `RicochetesUsados` (volta a zero quando outra começa).
  - `Cancelar()`: interrompe a investida em andamento e descarta o resto do avanço e os ricochetes; a recarga continua. O `InvestidaDoJogador` chama ao ser desligado (ex.: jogador travado no fim da onda), para o avanço não terminar sozinho quando ele volta.
  - `CalcularDirecao(entrada, frente, entradaMinima)` (estático): a entrada do controle, se for maior que o mínimo; senão, a frente do personagem no chão (+Z se a frente for vertical).
  - Valores não finitos ou tempo negativo geram `ArgumentException`.
- `AcertosDaInvestida` (C# puro, testada em EditMode): as regras dos contatos com inimigos. `Tocar(inimigo, normal, dano)` causa o dano, ricocheteia se for o caso e devolve uma `ReacaoAoInimigo`: `Ignora` (o contato não conta), `Atravessa`, `Ricocheteia` ou `Segura`. Um inimigo que já estava morto também é atravessado. `TemAcertoLiberado(inimigo)` só consulta o limite, e `Reiniciar()` precisa ser chamado sempre que uma investida começar.
  - Para cada inimigo, guarda quantos ricochetes a investida já tinha usado no último acerto. O registro é feito antes do dano, para um contato durante os avisos não acertar de novo. Se o dano for ignorado, o registro volta a ser o que era.
  - Inimigo nulo gera `ArgumentNullException`. Normal não finita e dano negativo ou não finito geram `ArgumentException`.
- `GatilhoDaInvestida` (C# puro): decide quando o botão dispara e guarda a `Carga` (0 a 1). `BonusMaximo(quantidade)` é o bônus da carga cheia, e `Bonus(carga, quantidade)`, o da carga atual. A distância e o dano usam o mesmo bônus. Com a entrada bloqueada, a carga fica guardada.
- `DefinicaoInvestida` (ScriptableObject, menu *Create > Coletor de Cristais > Definição de Investida*): *Multiplicador De Velocidade* 5, *Duracao* 0,25, *Recarga* 5, *Recarga Minima* 0,5, *Tempo De Carga* 1, *Dano De Referencia* 1, *Tamanho De Referencia* 1/3 e *Velocidade De Referencia* 3,5. `Parametros` monta o `ParametrosDeInvestida` com os valores base, e `ParametrosDeDano`, o `ParametrosDeDanoDaInvestida`. Um campo que ainda não está salvo no asset usa o valor padrão do código. As referências do dano não acompanham mudanças no asset `Corpo` nem na velocidade do jogador: os testes falham se elas ficarem diferentes do tamanho inicial ou da velocidade base das cenas.
- `InvestidaDoJogador` (`MonoBehaviour`, no `Jogador`, exige `CharacterController` e `MovimentoDoJogador`): lê o botão (*Acao Investida*, `Player/Investida`), chama `TentarIniciar()` e aplica o deslocamento com `CharacterController.Move`. Liga `MovimentoDoJogador.Suspenso` no início da investida e desliga no fim (ou ao ser desativado), sem escrever na flag nos outros quadros. A direção vem de `MovimentoDoJogador.LerEntrada()`, lida no quadro do botão. `TentarIniciar()` é público para testes pela CLI. `Liberar()` é chamado pelo efeito do café, e `EmInvestida` é lido pela `DeformacaoProcedural`.
  - `Recarga`, `Duracao`, `Ricochetes` e `ItensDeCarga` são `Atributo`s. Cada investida usa os valores do momento em que começa, calculados por `CalcularParametros(carga)`. O `RitmoDaRecarga` (base 1, mínimo 0) também é um `Atributo`, mas vale a cada quadro, inclusive no meio de uma recarga: ele vai para o `Investida.Atualizar`. A carga entra como um modificador multiplicativo da duração, só durante essa conta.
  - Com ricochetes, ou com `ParedeEnsanguentada` ligado (pode haver ricochete grátis), o avanço do quadro é dividido em passos de até 0,1 m, para a batida não deslizar muito antes de mudar a direção. Senão, o avanço é um passo só. Se um passo bater em mais de um obstáculo que não seja inimigo, vale a batida mais de frente.
  - **Contatos com inimigos:** o inimigo é o `VidaDoInimigo` do objeto do colisor ou do pai mais próximo que tiver um. Os contatos do passo, com inimigos e com a batida escolhida, são tratados depois dele, na ordem em que aconteceram, até um ricochete. Os seguintes só aconteceram porque o personagem deslizou.
  - **Atravessar:** quando um inimigo morre, o `Physics.IgnoreCollision` desliga a colisão entre o personagem e todos os colisores sólidos ligados desse inimigo. Os gatilhos continuam valendo, e um filho com a própria vida é outro inimigo. Depois, o personagem volta ao começo do passo e o repete, então não se desvia nem perde distância. Quem escuta a morte pode desligar ou destruir o inimigo na hora. Se cancelar a investida (`Investida.Cancelar()`), ela para ali.
  - `Bateu` avisa cada batida em algo que não é um inimigo, com o colisor e a posição do personagem na hora. O aviso vem depois do passo, e as batidas de um passo descartado não contam. Quem reage a uma batida usa esse aviso, não o `AplicandoInvestida`.
  - `TocarInimigo(inimigo, normal, colisor)` é para um inimigo que anda até o personagem. As regras são as mesmas, e fora de uma investida devolve `Ignora`. `CalcularDano()` devolve o dano de um acerto agora. Com valores inválidos na definição, registra um erro e devolve zero, e os inimigos vivos valem como paredes.
  - `TentarRicochetear(normal, colisor)` é usado pelo carrinho que alcança o personagem, e `RicocheteouEm(colisor)` diz se a investida em andamento já ricocheteou nele. Esse ricochete nunca é grátis.
  - **Ricochete grátis:** `ParedeEnsanguentada` (um `Func<Collider, Vector3, bool>`, ligado pelo `SangueDoJogador`) diz se o ponto batido tem sangue. Numa batida que não é inimigo, o ponto vem do `ControllerColliderHit.point`, e `RicocheteGratis(colisor, ponto)` decide se o `Investida.TentarRicochetear` é grátis.
  - `BloquearEntrada(origem)` e `LiberarEntrada(origem)` fazem o botão ser ignorado sem cancelar a investida nem a carga. Cada tela (a de ofertas e a de pausa) tem o próprio bloqueio e só libera o dela. `EntradaBloqueada` (só leitura) é verdadeira enquanto houver algum. `CancelarCarga()` é usado pelo `CorpoDoJogador`.
- `MalhaDeAnel` (estática, C# pura): `Gerar(raioInterno, raioExterno, segmentos, out vertices, out triangulos)` monta um anel plano no plano XZ, centrado na origem, com os triângulos virados para cima. Valores inválidos geram `ArgumentException`.
- `PulsoDoIndicador` (C# puro): `Atualizar(pronta, deltaTempo)` atualiza `Visivel` (só com a investida pronta) e `Escala` (meia senoide de 1 ao pico e de volta a 1, começando a cada passagem de "não pronta" para "pronta"); `EmPulso` diz se o pulso está acontecendo. Deixar de estar pronta cancela o pulso.
- `IndicadorDaInvestida` (`MonoBehaviour`, no filho `AnelDaInvestida` do `Jogador`, exige `MeshFilter` e `MeshRenderer`): gera a malha no `Awake` e, no `LateUpdate`, lê `InvestidaDoJogador.Investida.Pronta` (falso com o componente desligado), liga ou desliga o `MeshRenderer` e aplica a escala do pulso. Fica na altura dos pés do personagem (a base do `CharacterController` do pai, pela `RegraDeTamanho.AlturaDosPes`, mais *Altura Acima Dos Pes* 0,02), então acompanha chão elevado; sem `CharacterController`, fica a 0,02 m no mundo. Não gira com o personagem; como é filho do `Jogador`, cresce com o tamanho. Campos: *Investida* (vazio: procura no pai), *Raio Interno* 1, *Raio Externo* 1,2, *Segmentos* 48, *Altura Acima Dos Pes* 0,02, *Escala Do Pulso* 1,3 e *Duracao Do Pulso* 0,3. Valores inválidos registram um erro e desligam o componente.

**Decisões técnicas:**
- `InvestidaDoJogador` roda antes do `MovimentoDoJogador` (`[DefaultExecutionOrder(-10)]`). Assim, no quadro em que a investida começa, o movimento normal já fica suspenso e os dois não movem o personagem juntos.
- O `Physics.IgnoreCollision` não funciona com objetos marcados com `HideAndDontSave`. Os testes da travessia usam objetos comuns e os destroem no fim.
- A liberação fica no componente, não num atributo: é um sim ou não que vale até o fim da partida.
- O `MeshRenderer` do anel fica desligado na cena e só o `IndicadorDaInvestida` o liga. Assim, o pisca-pisca do `CorpoDoJogador` (que só mexe nos desenhos ligados no início) não interfere no anel. O anel não faz sombra.

**Como foi montado na Editor:**
1. **Ação:** em `InputSystem_Actions`, no mapa *Player*, adicione a ação `Investida` (*Action Type* *Button*), com os bindings *Space [Keyboard]* (esquema Keyboard&Mouse) e *Right Trigger [Gamepad]* (esquema Gamepad). Salve o asset.
2. **Valores:** em `Assets/Dados/Habilidades`, *Create > Coletor de Cristais > Definição de Investida* (`Investida`), com os valores padrão.
3. **Jogador:** adicione `Investida Do Jogador` ao `Jogador`. Em *Acao Investida*, escolha `Player/Investida`; em *Definicao*, o asset `Investida`.
4. **Item:** o café (passo 7 de "Cristais coletáveis").
5. **Anel:** material `Assets/Materiais/AnelInvestida` (URP Unlit, ciano (0,2; 0,9; 1)). No `Jogador`, um filho vazio `AnelDaInvestida` com `Mesh Filter`, `Mesh Renderer` (desligado, material `AnelInvestida`, sem sombras) e `Indicador Da Investida` (*Investida* o `Jogador`).

## Vida dos inimigos
**Como funciona:** um inimigo começa com a vida cheia, perde o dano de cada acerto e morre quando ela acaba, uma única vez. A mesma base serve para inimigos comuns e chefes. O Bote causa dano a eles (ver "Investida"). O primeiro inimigo é o faxineiro, que aparece nas ondas 2 e 3 do Mercadinho, e um faxineiro maior é o chefe da onda 1 (ver "Faxineiro"). A Arena não tem inimigos. A vida do Carniça é o tamanho dele (ver "Corpo e tamanho").

**Código** (`Assets/Scripts/Combate/`):
- `Vida` (C# puro, testada em EditMode): `Maxima`, `Atual`, `Acabou`, `ReceberDano(dano)` e `Curar(valor)`. A vida nunca fica negativa nem passa da máxima. Dano zero, ou depois que ela acaba, é ignorado; cura zero, ou depois que ela acaba, também (um morto não volta). `Curar` devolve quanto a vida subiu de fato. Vida máxima não finita ou que não seja maior que zero, e dano ou cura negativos ou não finitos, geram `ArgumentException`.
- `ResultadoDoDano` (enum): `Ignorado`, `Dano` (perdeu vida e continua vivo) ou `Morte`.
- `IRecebeDano` (interface): `Morto` e `ReceberDano(dano)`. É o que as regras do Bote usam (ver "Investida"), sem depender do componente.
- `VidaDoInimigo` (`MonoBehaviour` que implementa `IRecebeDano`, um por objeto): cria a `Vida` no `Awake`, com a *Vida Maxima* do Inspector (1 por padrão).
  - `ReceberDano(dano)` devolve o `ResultadoDoDano`, e `Curar(valor)`, quanto a vida subiu (com o componente desligado ou morto, nada). `Maxima`, `Atual`, `Morto` e `PodeReceberDano` são só leitura. A vida só muda por `ReceberDano` e `Curar`, então os avisos não são pulados.
  - `LevouDano` avisa a cada dano, inclusive o que mata. O valor é o dano do acerto, que pode ser maior que a vida que restava. `Morreu` avisa uma vez, depois dele. `Curou` avisa a cada cura que fez a vida subir, com quanto ela subiu. Nos avisos, a vida já está atualizada.
  - Com o componente ou o objeto desligado, o dano é ignorado. Com uma *Vida Maxima* inválida, aparece um erro no Console, e o inimigo não recebe dano nem morre.
  - O componente não desliga, não apaga nem anima o inimigo: isso fica com quem escuta os avisos.

**Decisões técnicas:**
- Um resto de até 0,01% da vida máxima conta como zero. Sem isso, o arredondamento dos números poderia exigir um acerto a mais (ex.: três danos de 1/3 contra a vida 1). A tolerância é proporcional, então funciona igual com vidas grandes e pequenas.

**Para dar vida a um inimigo:**
1. Adicione `Vida Do Inimigo` ao objeto dele e ajuste a *Vida Maxima*. Os colisores sólidos ficam nesse objeto ou nos filhos. Um filho com a própria `Vida Do Inimigo` é outro inimigo.
2. Escute `LevouDano` e `Morreu` no script do inimigo. Com isso, o Bote já funciona contra ele.
3. Se ele puder andar até o personagem durante um Bote, trate esse contato com `InvestidaDoJogador.TocarInimigo`. O Bote só percebe sozinho os contatos do próprio avanço.
4. Se ele andar com um `CharacterController`, cuidado com o *Step Offset*. Nos testes, com 0,3 (o padrão), um inimigo vivo que vinha de frente subiu no Carniça de tamanho 1/3, parado nele num Bote sem ricochetes. Com 0, não subiu.

## Faxineiro
**Como funciona no jogo:** o faxineiro é o primeiro inimigo do Mercadinho, o funcionário da limpeza. Ele aparece nas ondas 2 e 3 (ver "Reaparecimento"), e um faxineiro maior é o chefe da onda 1 (ver "Chefe faxineiro"). A Arena não tem faxineiros.
- **Ronda:** anda de leste a oeste a **1,5 m/s** e vira logo antes de bater em algo (paredes, peças, móveis, outro faxineiro ou o Carniça), deixando **0,1 m** de folga. Preso dos dois lados, fica parado. Os itens do chão não o seguram.
- **Perseguição:** quando o Carniça chega a até **3 m** (entre as bordas) e nada além dele está no caminho reto até ele, o faxineiro o persegue em linha reta, na mesma velocidade, e para a 0,1 m dele (perto o bastante para o toque). Desiste quando a distância passa de **5 m** ou algo fecha o caminho (paredes, peças, móveis, carrinhos ou outro faxineiro), e volta à ronda de leste a oeste ali mesmo, no sentido em x para onde estava virado.
- **Carrinhos:** um carrinho que o alcança o empurra na direção em que anda, **sem dano**. Ele não atravessa paredes nem peças: sem espaço atrás dele, o carrinho volta, como diante do Carniça sem saída. O faxineiro morto não é empurrado: o carrinho passa pelo corpo.
- **Vida 1:** cai com 1 Bote no tamanho e na velocidade iniciais (ver "Investida" e "Vida dos inimigos"). O Bote atravessa o faxineiro que morre.
- **Morte:** toca a animação de morrer (0,33 s), fica **1 s** caído e some. Desde a morte, nada colide com o corpo.
- **Itens da morte:** morto pelo Bote ou comido, ele derruba **1 carne** e um **drop aleatório**, com a mesma chance: **um produto** (lata, refrigerante, garrafa, biscoito, pão, tomate ou picolé, cada um com a mesma chance) **ou 2 cristais de experiência**. O faxineiro não dá experiência própria; ela vem dos itens.
  - Os itens saem do meio do corpo e caem em arco (0,4 s, subindo 0,6 m) numa roda de **0,5 m** em volta de onde ele morreu. Só podem ser coletados no chão.
  - Um lugar da roda num vão, atrás de uma parede ou sem 0,4 m livres em volta não é usado: o item tenta a metade do raio e, por fim, cai onde ele morreu.
- **Sangue:** morto pelo Bote ou comido, ele deixa uma poça de sangue nos pés. A do chefe tem o dobro da largura. A morte também respinga na parede ou no móvel mais próximo, a até 1 m do corpo. Vivo, ele limpa as poças que tocam o corpo dele, e o chefe também (ver "Sangue").
- **Toque:** quando encosta no Carniça (até **0,15 m** entre as bordas), seja ele ou o Carniça quem anda:
  - **Carniça menor que 1,5:** leva uma **batida fraca**. Encolhe **1/12** e é jogado **1,5 m** para longe do faxineiro. O resto é como a batida de um carrinho: 1 s de invulnerabilidade, 33% de chance de carne estragada e derrota abaixo do tamanho mínimo (ver "Corpo e tamanho").
  - **Carniça a partir de 1,5:** come o faxineiro só de encostar, sem encolher. Ele morre como num Bote.
  - **Barreira de gelo:** com um bloqueio pronto, a batida fraca é bloqueada como a de um carrinho. Perto do Carniça (até **2 m**, do centro do Carniça até a borda do faxineiro), o faxineiro anda **50%** mais devagar.
  - **Durante um Bote:** o toque nunca machuca. Se o faxineiro anda contra o Carniça, o contato segue as regras do Bote para um inimigo que anda até ele (ver "Investida"): o faxineiro pode morrer. Comer a partir de 1,5 continua valendo.
  - Como o faxineiro vira só a 0,1 m de algo, ele chega a encostar antes de virar diante do Carniça: um Carniça parado leva a batida, e não um desvio.
- **Fora de uma onda** e da luta com o chefe, ele para e fica na animação parada. Na pausa e na escolha de oferta, também para, junto com o resto do jogo.
- **Reaparecimento:** no Mercadinho, no começo da onda 2 entra um faxineiro, e depois um a cada **20 s** de onda, se houver menos de **3** vivos. Com 3 vivos, a vez se perde, e o próximo só vem na vez seguinte.
  - O relógio só anda durante as ondas e continua da onda 2 para a 3. Em duas ondas de 150 s, são 15 vezes: no máximo 15 faxineiros por partida.
  - Ele entra **fora da tela**, com 1 m de margem em volta, num lugar livre do salão (a área dos itens novos, sem o fundo, as três áreas menores e as paredes internas). Depois, ronda e persegue em qualquer lugar.
  - Os vivos continuam de uma onda para a outra. No chefe da onda 2, eles param, e ninguém entra. Na luta com o chefe da onda 1, ninguém reaparece, e o relógio não anda.
- **Chefe faxineiro:** é o chefe da onda 1 do Mercadinho. Quando o tempo da onda 1 acaba, ele entra **fora da tela**, num lugar livre do salão, como os faxineiros do reaparecimento, mas com a cápsula dele.
  - O Carniça continua jogando: anda, dá o Bote, coleta e leva dano. Os carrinhos andam, a pausa e as ofertas funcionam, e o cronômetro fica em 0:00, sem mensagem no centro da tela. Qualquer tecla não vence o chefe, e a câmera continua seguindo o Carniça.
  - Ele tem **2× o tamanho** (cerca de 1,44 m) e **vida 3**: no tamanho e na velocidade iniciais, cai com 3 acertos do Bote; maior ou mais rápido, o Carniça precisa de menos (ver "Investida"). Ronda, persegue e machuca como os outros, com os mesmos valores.
  - Ele **não pode ser comido** só de encostar: um Carniça grande também leva a batida fraca.
  - Ao morrer, derruba **4 carnes**, sem drop aleatório, e a **onda 2 começa na hora**, com os itens novos dela.
  - Se o Carniça perder durante a luta, ela acaba ali, como numa onda.
- **Visual:** o funcionário do Mini Shop (`character-employee`), na escala 1: cerca de 0,72 m de altura, perto do Carniça no começo (0,67 m de largura).

Os valores ficam no asset `Assets/Dados/Inimigos/Faxineiro` (*Velocidade* 1,5, *Folga Para Virar* 0,1, *Tempo Caido* 1, *Alcance Do Toque* 0,15, *Dano Do Toque* 1/12, *Distancia Do Tranco* 1,5, *Tamanho Para Comer* 1,5, *Pode Ser Comido* ligado, *Distancia Para Perseguir* 3, *Distancia Para Desistir* 5 e os itens: *Prefab Da Carne* `Comida_Carne`, *Carnes* 1, *Drop Aleatorio* ligado, *Chance De Produto* 0,5, *Produtos* (os 7 `Produto_*`), *Prefab Do Cristal* `Cristal_Experiencia`, *Cristais No Drop* 2, *Raio Dos Itens* 0,5, *Altura Dos Itens* 0,8, *Duracao Da Queda Dos Itens* 0,4 e *Altura Do Arco Dos Itens* 0,6) e podem ser ajustados no Inspector. A lentidão perto da barreira usa os valores do asset `Barreira`. O chefe usa o asset `Assets/Dados/Inimigos/FaxineiroChefe`, uma cópia do `Faxineiro` com *Carnes* 4, *Drop Aleatorio* desligado e *Pode Ser Comido* desligado. O reaparecimento usa o asset `Assets/Dados/Inimigos/ReaparecimentoDosFaxineiros` (*Prefab* `Faxineiro`, *Prefab Do Chefe* `FaxineiroChefe`, *Primeira Onda* 2, *Intervalo* 20, *Maximo De Vivos* 3, *Margem Da Tela* 1, *Folga Em Volta* 0,1 e *Tentativas* 200).

**Código** (`Assets/Scripts/Inimigos/`):
- `RondaDoFaxineiro` (C# puro, testada em EditMode): `Sentido` (+1 leste, −1 oeste), `Parado` e `Passo(distancia, livreAFrente, livreAtras, folga)`, que devolve o deslocamento em x.
  - Se o passo deixaria menos que a folga à frente, ele vira e anda no outro sentido.
  - `Apontar(sentido)` muda o sentido sem andar (ao voltar de uma perseguição).
  - Nunca anda mais que o espaço livre menos a folga, e vira no máximo uma vez por passo.
  - Valores inválidos geram `ArgumentException`. O espaço livre pode ser infinito.
- `ToqueDoFaxineiro` (estática, C# puro, testada em EditMode): as regras do toque, no chão (x = X, y = Z do mundo).
  - `Folga` (espaço entre as bordas das duas cápsulas, negativo se uma entrou na outra) e `Encostou(folga, alcance)`.
  - `DirecaoDoTranco`: para longe do faxineiro; com os dois no mesmo ponto, no sentido da ronda.
  - `AndaParaOJogador(passo, faxineiro, jogador)`: se o passo do quadro, no chão, foi na direção do Carniça (produto escalar positivo).
  - `Escolher(encostou, emBote, tratadoPeloBote, tamanho, tamanhoParaComer)` devolve uma `ReacaoAoToque` (`Nenhuma`, `Comer` ou `Bater`). Comer tem uma tolerância de 0,0001 (`ToleranciaDoTamanho`), porque as somas de frações podem ficar um pouco abaixo do valor exato.
  - Valores inválidos geram `ArgumentException`.
- `PerseguicaoDoFaxineiro` (C# puro, testada em EditMode): `DistanciaParaComecar`, `DistanciaParaDesistir` (não menor que a de começar) e `Perseguindo`.
  - `Atualizar(distancia, caminhoLivre)`: com o caminho fechado ou acima da distância de desistir, para; até a de começar, começa; entre as duas, mantém o que estava.
  - `Parar()` e `Passo(ateOJogador, distancia, livreAFrente, folga)`, o passo em linha reta até o Carniça, sem passar do espaço livre menos a folga.
  - Valores inválidos geram `ArgumentException`.
- `ItensDoFaxineiro` (estática, C# puro, testada em EditMode):
  - `Sortear(carnes, comDropAleatorio, chanceDeProduto, cristais, quantidadeDeProdutos, sorteioDoTipo, sorteioDoProduto)` devolve um `ItensSorteados` (`Carnes`, `Produto`, o índice na lista ou −1, `Cristais` e `Total`). O drop aleatório é um produto quando o sorteio do tipo fica abaixo da chance (`SorteioDeDrop.Sorteou`); sem produtos na lista, são sempre cristais. Há uma forma com `System.Random`.
  - `Posicao(centro, indice, total, raio, giro)`: um item sozinho cai no centro; vários, numa roda igualmente espaçada.
  - Valores inválidos geram `ArgumentException`.
- `DefinicaoFaxineiro` (ScriptableObject, menu *Create > Coletor de Cristais > Definição de Faxineiro*): *Velocidade*, *Folga Para Virar*, *Tempo Caido*, *Alcance Do Toque*, *Dano Do Toque*, *Distancia Do Tranco*, *Tamanho Para Comer*, *Pode Ser Comido* e os campos dos itens (seção *Itens*).
- `Faxineiro` (`MonoBehaviour`, exige `CapsuleCollider` e `VidaDoInimigo`):
  - **Medida e movimento:** `EspacoLivre(direcao, alcance, ignorar)` mede (pela `MedidaDaCapsula`, comum ao chefe da arena), com um `CapsuleCast` do próprio colisor, quanto ele pode andar até algo sólido (infinito se não houver nada no alcance). Ignora os gatilhos, os próprios colisores, as superfícies viradas para cima (o piso) e, se dado, um objeto com os filhos. `EspacoLivre(sentido, alcance)` mede em x. `Andar(segundos)` anda a ronda pelo `transform`, sem física, e o vira para o sentido em que anda. `UltimoPasso` guarda o último passo no chão. São públicos para testes pela CLI.
  - **Perseguição:** a cada quadro da onda, `Mover(segundos)` atualiza a `Perseguicao` (criada no `Start` com os valores da definição; com valores inválidos, registra um erro e só faz a ronda) e persegue ou anda a ronda. A distância é a folga entre as bordas (`ToqueDoFaxineiro.Folga`). O caminho (`CaminhoLivreAteOJogador`) só é medido quando a distância permite perseguir: é o `EspacoLivre` até o centro do Carniça, ignorando o Carniça. Sem o Carniça (sem nível no pai ou com o `CharacterController` desligado), desiste.
  - **Fora de uma onda:** com um `ControladorDoNivel` no pai, ele só anda durante uma onda ou a luta com o chefe (`EmJogo`). Sem nível no pai, anda sempre.
  - **Toque:** a cada quadro da onda, depois de andar, `Tocar()` (público para testes pela CLI) confere o toque com o Carniça. Os componentes dele vêm do `ControladorDoNivel` (`ControleDoJogador`, `CorpoDoJogador`, `InvestidaDoJogador`); sem nível no pai, não há toque. O raio do Carniça é o do `CharacterController` vezes a escala dele.
    - Se o Carniça está num Bote e o faxineiro andou até ele nesse quadro (`UltimoPasso`), o contato vai antes para `InvestidaDoJogador.TocarInimigo`. Os contatos do próprio avanço do Bote já são tratados pela investida.
    - Comer chama `VidaDoInimigo.ReceberDano` com a vida inteira. Com *Pode Ser Comido* desligado, o tamanho para comer passa a ser infinito, e o Carniça leva a batida em qualquer tamanho. A batida fraca chama `CorpoDoJogador.ReceberBatida(direcao, dano, distanciaDoTranco)`, que passa pela barreira, pela invulnerabilidade e pelo sorteio da carne estragada.
  - **Barreira:** a velocidade da ronda é multiplicada por `BarreiraDoJogador.FatorDeVelocidade`, com a distância do centro do Carniça até a borda do faxineiro.
  - **Empurrão dos carrinhos:** `SerEmpurrado(baseDoCarrinho, movimento, carrinho)` (chamado pelo `CarrinhoVaiEVem`; público para testes pela CLI) calcula o `Empurrao.Calcular` com o raio dele e 0,01 m de folga, encurta o empurrão ao `EspacoLivre` na direção dele (`Empurrao.Limitar`, sem contar o carrinho) e anda pelo `transform`. Devolve se faltou espaço. Morto ou com o colisor desligado, não faz nada. Não causa dano.
  - **Animator do modelo:** o bool `Andando` e o gatilho `Morrer`.
  - **Morte:** escuta `VidaDoInimigo.Morreu`, desliga o colisor e some depois de `DuracaoDoCorpo`: a animação de morrer (campo *Animacao De Morrer*) mais o *Tempo Caido*.
  - Sem definição, registra um erro e não anda.
- `DropDoFaxineiro` (`MonoBehaviour`, exige `Faxineiro`): escuta `VidaDoInimigo.Morreu` e chama `Derrubar()` (público para testes pela CLI), que sorteia os itens com o `Sorteio` do `ControladorDoNivel` do pai e os cria no *Grupo De Itens* dele, caindo com `QuedaDoItem.Derrubar`. Sem nível no pai ou sem definição, não derruba nada. Sem um prefab de item na definição, avisa no Console uma vez e derruba os outros.
  - O lugar de cada item é conferido como o dos produtos das prateleiras: fora dos vãos do nível, com linha reta livre a partir do centro e uma esfera de 0,4 m livre na altura do item. O Carniça, os carrinhos e os inimigos não contam como obstáculo.
- `SangueDoFaxineiro` (`MonoBehaviour`, exige `VidaDoInimigo`): escuta `VidaDoInimigo.Morreu` e chama `Sangrar()` (público para testes pela CLI), que cria a poça no `SangueNoChao` do nível (o primeiro nos filhos do `ControladorDoNivel` do pai), nos pés do faxineiro, com a escala dele (`lossyScale.x`) e a semente do `Sorteio` do nível. Sem nível ou sem sangue no nível, não faz nada.
  - **Limpeza:** a cada quadro, `Limpar(segundos)` (público para testes pela CLI), com o `Time.deltaTime`, chama `SangueNoChao.Limpar(posição, segundos, Alcance)`, só com ele vivo e o nível em jogo (`ControladorDoNivel.EmJogo`: numa onda ou na luta com o chefe). `Alcance` é o raio do `CapsuleCollider` vezes a escala: 0,22 m no faxineiro e 0,44 m no chefe. Sem colisor, é zero, e só o centro limpa.
  - **Respingo:** na morte, depois da poça, `Respingar()` (público para testes pela CLI) lança `DirecoesDoRespingo` (16) raios horizontais do centro do `CapsuleCollider`, com o comprimento de *Alcance Do Respingo* mais o `Alcance`, ignorando os gatilhos. Entre as batidas que `MarcasDeSangue.PodeManchar` aceita, a mais próxima ganha uma mancha de *Largura Do Respingo* vezes a escala, pelas `MarcasDeSangue` do nível (a primeira nos filhos do `ControladorDoNivel`). Sem elas ou sem batida, não faz nada.
- `RegraDoReaparecimento` (C# puro, testada em EditMode): `PrimeiraOnda`, `Intervalo`, `MaximoDeVivos`, `Chamadas`, `Criados` e `Pendente`.
  - `Atualizar(segundos, onda, vivos)` anda o relógio só a partir da primeira onda: a primeira vez é no primeiro quadro dela, e as outras, a cada intervalo. Se a vez chega com o máximo de vivos, ela se perde. Devolve se um faxineiro deve ser criado agora.
  - A vez fica pendente até `Confirmar()` (ex.: sem lugar fora da tela, quem chama tenta de novo no quadro seguinte). Vezes que vencem nesse meio-tempo não se somam.
  - `Sortear(area, proibidas, sorteio, aceita, tentativas, out lugar)` sorteia um lugar na área, fora das áreas proibidas e aceito pelo teste de quem chama.
  - Valores inválidos geram `ArgumentException`, e `Confirmar()` sem vez pendente, `InvalidOperationException`.
- `DefinicaoReaparecimento` (ScriptableObject, menu *Create > Coletor de Cristais > Definição de Reaparecimento*): *Prefab*, *Prefab Do Chefe*, *Primeira Onda*, *Intervalo*, *Maximo De Vivos*, *Margem Da Tela*, *Folga Em Volta* e *Tentativas*.
- `ReaparecimentoDosFaxineiros` (`MonoBehaviour`, exige `ControladorDoNivel`; no objeto `Nivel` do Mercadinho): *Definicao*, *Camera Do Jogo* (vazio: a câmera principal) e *Grupo* (o pai dos faxineiros novos, `Nivel/Faxineiros`; vazio: o próprio nível).
  - A cada quadro de uma onda da partida do nível (`ControladorDoNivel.Partida`), `Atualizar(segundos, onda)` (público para testes pela CLI) passa o tempo e os vivos para a regra e, na vez, cria o faxineiro no chão do nível, virado para o leste, com o nome `Faxineiro_<n>`. Sem partida, ninguém entra.
  - O lugar vem de `RegraDoReaparecimento.Sortear` na *Area Dos Itens Novos* do nível, fora das *Zonas Sem Itens Novos*. `ForaDaTela(lugar)` confere a caixa do faxineiro, aumentada pela *Margem Da Tela*, contra os planos da câmera. `Livre(lugar)` confere, com um `CheckCapsule` da cápsula do prefab mais a *Folga Em Volta*, que não há nada sólido (gatilhos e piso não contam).
  - `Vivos` conta só os criados por ele e ainda não mortos. O chefe não conta.
  - **Chefe:** na luta com o chefe de uma onda que não é a última (`CicloDaPartida.EmLuta`, fora da `EmLutaDaArena`), se ainda não há um chefe em cena, `TrazerChefe()` (público para testes pela CLI) cria o *Prefab Do Chefe* do mesmo jeito: fora da tela e num lugar livre, medidos com a cápsula e a escala dele (`ChefeForaDaTela` e `LivreParaOChefe`). Sem lugar, tenta de novo no quadro seguinte. O chefe fica no *Grupo*, com o nome do prefab, e é dado por `Chefe` enquanto vive. Quando ele morre (`VidaDoInimigo.Morreu`), chama `ControladorDaPartida.VencerLuta()`.
  - Sem um *Prefab Do Chefe* com `Faxineiro` e `CapsuleCollider`, a luta registra um erro e acaba na hora, para o jogo não travar.
  - Sem definição ou sem um prefab com `Faxineiro` e `CapsuleCollider`, ou com valores inválidos, registra um erro e se desliga. Sem área dos itens novos no nível ou sem câmera, avisa uma vez e ninguém entra.

**Prefab** (`Assets/Prefabs/Faxineiro.prefab`):
- **Raiz:** `CapsuleCollider` (raio 0,22 m, altura 0,72 m, com a base a 0,05 m do chão, para a medida não contar o piso), `Rigidbody` cinemático (o colisor se move), `VidaDoInimigo` (*Vida Maxima* 1), `Faxineiro` (*Definicao* `Faxineiro`, *Animador* o do `Modelo` e *Animacao De Morrer* `die`), `DropDoFaxineiro` e `SangueDoFaxineiro`.
- **Filho `Modelo`:** o FBX `character-employee`, com um `Animator` (controlador `Assets/Animacoes/Faxineiro`, sem *Root Motion*).
- **Chefe** (`Assets/Prefabs/FaxineiroChefe.prefab`): variante do `Faxineiro`, com a escala da raiz 2 (a cápsula, o modelo e as medidas crescem juntos), *Vida Maxima* 3 e *Definicao* `FaxineiroChefe`.
- O Animator Controller tem os estados `Parado` (`idle`, o padrão), `Andando` (`walk`) e `Morrendo` (`die`). `Parado` e `Andando` trocam pelo bool `Andando`, em 0,1 s, e qualquer estado vai para `Morrendo` pelo gatilho `Morrer`.
- No *Model Importer* do `character-employee` (aba *Animation*), `walk` e `idle` estão com *Loop Time* ligado. O rig é `Generic`, sem avatar.

**Decisões técnicas:**
- A distância da perseguição é medida entre as bordas, como a do toque. Assim, um Carniça grande é perseguido quando a borda dele chega a 3 m, e não o centro.
- Perseguindo, o faxineiro não desvia de nada: como o caminho reto precisa estar livre, ele só para diante do Carniça ou desiste quando algo entra no caminho.
- O faxineiro anda pelo `transform`, e não com um `CharacterController`, porque ele para antes de encostar em qualquer coisa. Assim, ele não sobe no Carniça, o problema do *Step Offset* em "Vida dos inimigos".
- A ronda mede o espaço a cada quadro, então um obstáculo que aparece na frente (ex.: o Carniça) também o faz virar. Contra o Carniça, a folga medida em Play Mode foi de cerca de 8 cm, um pouco menor que os 10 cm da *Folga Para Virar*. O *Alcance Do Toque* (0,15 m) é maior que essa folga, então o toque acontece antes da virada.
- O toque é medido pela distância entre as cápsulas, e não por colisão, porque o faxineiro se move pelo `transform` e para antes de encostar.
- Os produtos do drop ficam numa lista própria da definição, e não na lista do nível (`DefinicaoNivel.Produtos`), que tem só os produtos das prateleiras.
- As zonas sem itens novos do nível (o fundo e as áreas) não barram os itens da morte: eles só não caem nos vãos, como os produtos das prateleiras, que também ficam ao alcance.
- Durante um Bote, só os contatos em que o faxineiro anda até o Carniça vão para `TocarInimigo`. Assim, o mesmo contato não é tratado duas vezes (pelo Bote e pelo faxineiro).
- O empurrão do carrinho no faxineiro não precisa da pele do Carniça: sem `CharacterController`, ele não se afasta sozinho de nada, então basta não entrar no que está atrás. O Carniça conta como obstáculo atrás dele.
- O lugar de reaparecer usa a área e as zonas dos itens novos do nível, que já deixam de fora o fundo, as três áreas menores e as paredes internas. O resto (peças, móveis, carrinhos, o Carniça e outros faxineiros) a física confere.
- Fora da tela é conferido com os planos da câmera contra uma caixa em volta do faxineiro, e não com um retângulo no chão, porque a câmera é inclinada e a caixa cobre o desenho em toda a altura.
- O relógio do reaparecimento é o tempo do jogo durante as ondas, e não o cronômetro da partida, que pode ficar parado em zero num nível com vão enquanto segura o fim da onda.
- O chefe faxineiro entra pelo `ReaparecimentoDosFaxineiros`, que já sabe achar um lugar fora da tela e livre, e é uma variante do prefab, com a escala na raiz. Assim, a ronda, a perseguição, o toque e o empurrão usam o tamanho dele sem código próprio.
- A partida decide quando há luta (*Ondas Com Luta* da `DefinicaoPartida`), e o nível traz o chefe. Se o nível não puder trazê-lo, a luta acaba na hora, em vez de travar o jogo.
- O carrinho empurra o Carniça antes dos faxineiros. Se o Carniça fica sem saída, os faxineiros não são empurrados nesse quadro. Se um faxineiro fica sem saída, o Carniça pode ter sido empurrado nesse quadro (no máximo um passo do carrinho), antes de o carrinho voltar.

## Chefe da arena
**Como funciona no jogo:** o chefe da arena do Mercadinho é o Meat Monstrosity, o monstro de carne que aparece na vez do chefe da onda 2. Na onda 3, ele luta.
- **Apresentação:** quando o tempo da onda 3 acaba, o jogo para, a câmera vai até ele (0,6 s), mostra "Chefe da arena!" e volta ao Carniça. A apresentação inteira dura **2,1 s**, e a tecla não a pula. Durante ela, o Carniça fica travado, e um Bote em andamento para.
- **Luta:** depois da apresentação, o jogo continua como numa onda, com o cronômetro parado em 0:00, sem mensagem: o Carniça anda, dá o Bote, coleta e leva dano; as ofertas, a pausa e os carrinhos também funcionam. A câmera segue o Carniça.
- **Carne:** se houver uma **carne crua** no chão a até **6 m** da borda dele, ele vai buscar a mais perto antes de perseguir o Carniça, pelo mesmo caminho. Ao encostar nela, a carne some, ele recupera **1 de vida** (sem passar de 3) e o **último membro que caiu volta**. A carne estragada, as carnes ainda caindo e as que ele não alcança pelos corredores não contam. Se o Carniça coletar a carne antes, ele volta a persegui-lo.
- **Perseguição:** o chefe começa onde aparece (no fim do corredor central) e persegue o Carniça a **2 m/s**, com a animação de andar, **contornando as peças, as paredes e os móveis** pelos corredores. Ele entra em qualquer lugar onde o Carniça possa estar: o fundo, a área dos funcionários, o banheiro e a limpeza. **Não há refúgio.** Perto do Carniça, sem nada no meio, vai direto até ele e para a **0,1 m**. Faxineiros e carrinhos não entram no caminho: diante deles, o chefe para até a passagem abrir.
- **Toque:** quando encosta no Carniça (até **0,15 m** entre as bordas), dá uma **batida forte**, em qualquer tamanho: o Carniça encolhe **1/4** e é jogado **3 m** para longe. O resto é como a batida de um carrinho: 1 s de invulnerabilidade, 33% de chance de carne estragada e derrota abaixo do tamanho mínimo (ver "Corpo e tamanho"). O chefe **nunca é comido**.
- **Barreira de gelo:** com um bloqueio pronto, a batida forte é bloqueada como a de um carrinho. Perto do Carniça (até **2 m**, do centro do Carniça até a borda do chefe), o chefe anda **50%** mais devagar, como os faxineiros.
- **Durante um Bote:** o toque nunca machuca. Se o chefe anda contra o Carniça, o contato segue as regras do Bote para um inimigo que anda até ele (ver "Investida").
- **Vida 3**, com o dano normal do Bote (ver "Investida" e "Vida dos inimigos"): no tamanho e na velocidade iniciais, cai com 3 acertos; maior, mais rápido ou com ricochetes, o Carniça precisa de menos, até um só. Um acerto que não o mata segue as regras de sempre: ricocheteia se houver ricochete; senão, ele segura o Bote como uma parede.
- **Membros:** a cada ponto de vida perdido, cai um membro, nesta ordem: **braço esquerdo, braço direito e cabeça**. A cabeça é o golpe final. Um acerto que tira mais de um ponto derruba mais de um membro. O membro some do desenho, e o pedaço dele sai voando para o lado do membro e cai **0,6 m** além da borda dele.
- **Membro caído:** é um item que vale por **duas carnes**: tamanho **+1/3** e **4 pontos** de experiência, com ímã reduzido, como a carne. Na primeira coleta, aparece o cartaz "Membro do chefe".
- **Morte:** quando a vida acaba, cai a cabeça e **4 carnes** caem numa roda em volta dele (1,2 m). Ele tomba para trás em **0,5 s**, fica **1 s** no chão e some. Só então vem a vitória ("Arena concluída!"). Enquanto ele cai, o jogo continua, e o Carniça pode coletar os itens.
- **Carrinhos:** o chefe não é empurrado. Um carrinho que chega a ele pela frente volta, como diante do Carniça sem saída, sem dano.

**Como funciona no código** (em `Assets/Scripts/Inimigos/`):
- `MembrosDoChefe` (C# puro): `FaltandoPelaVida(maxima, atual, total)` diz quantos membros faltam: as partes inteiras da vida perdida, cada uma de `maxima / total`, com a mesma tolerância de 0,01% da `Vida`, de 0 até o total (na morte, todos). `Atualizar(maxima, atual, caidos, voltaram)` guarda o novo `Faltando` e diz os índices que caíram, na ordem, e os que voltaram, do último que caiu para o primeiro. `Falta(indice)`. Valores inválidos geram `ArgumentException`.
- `MorteDoChefe` (struct, C# pura): `TempoTombando` e `TempoCaido` (≥ 0, validados), `Duracao`, `Inclinacao(tempo)` (de 0 a 1) e `Sumiu(tempo)`.
- `AlvoDoChefe` (estático, C# puro): `Escolher(chefe, carnes, alcance)` devolve o índice da carne mais perto até o alcance (na distância igual, a primeira) ou `Carnica` (-1).
- `MembroDoChefe` (classe serializável): *Osso* (o nome do osso do modelo, que some com os filhos) e *Pedaco* (o prefab do item que cai).
- `LugarDosItens` (estático): `Livre(centro, lugar, altura, alturaDoItem, nivel)` diz se um item derrubado por um inimigo pode cair no lugar: fora dos vãos, com linha reta livre a partir do centro e 0,4 m livres em volta (o Carniça, os carrinhos e os inimigos não contam). É comum ao `DropDoFaxineiro` e ao chefe.
- `ParametrosDoChefeDaArena` (struct): `Velocidade` (> 0), `Folga` (≥ 0), `AlcanceDoToque` (≥ 0), `DanoDoToque` (> 0) e `DistanciaDoTranco` (≥ 0), validados no construtor (`ArgumentException`).
- `DefinicaoChefeDaArena` (ScriptableObject, menu *Create > Coletor de Cristais > Definição do Chefe da Arena*): *Velocidade* 2, *Folga* 0,1 e, em *Toque*, *Alcance Do Toque* 0,15, *Dano Do Toque* 0,25 e *Distancia Do Tranco* 3. `Parametros` devolve os valores validados. Em *Carne*: *Carne* (o item que ele come, `Carne`), *Alcance Da Carne* 6 (da borda dele até o centro da carne) e *Vida Por Carne* 1. Em *Membros*: a lista *Membros* (`l.arm.1` com `Membro_BracoEsquerdo`, `r.arm` com `Membro_BracoDireito` e `head` com `Membro_Cabeca`, preenchida pelo `CortadorDeMembros`) e *Distancia Do Pedaco* 0,6. Em *Morte*: *Prefab Da Carne* (`Comida_Carne`), *Carnes* 4, *Raio Das Carnes* 1,2, *Tempo Tombando* 0,5 e *Tempo Caido* 1 (`Morte` devolve a `MorteDoChefe` validada). Em *Queda dos itens*: *Altura Dos Itens* 0,8, *Duracao Da Queda Dos Itens* 0,4 e *Altura Do Arco Dos Itens* 0,6, como os do faxineiro. O asset é `Assets/Dados/Inimigos/ChefeDaArena`.
- `MedidaDaCapsula` (classe estática): `Raio(colisor)` e `EspacoLivre(colisor, direcao, alcance, ignorar)`, a medida com `CapsuleCast` do próprio colisor, comum ao faxineiro e ao chefe (ver "Faxineiro").
- `ChefeDaArena` (`MonoBehaviour`, exige `CapsuleCollider` e `VidaDoInimigo`): *Definicao*, *Nivel* (o `ControladorDoNivel` da cena, que dá o Carniça, o corpo, a barreira, a investida e a partida) e *Animador* (opcional, com o bool `Andando`).
  - `EmLuta`: pronto, com o nível em jogo e, se houver partida, na luta com o chefe da arena (`CicloDaPartida.EmLutaDaArena`). Só então o `Update` chama `Mover` e `Tocar`, então ele fica parado na apresentação, na pausa, nas ofertas e no quadro em que a onda 3 começa, antes de a `ApresentacaoDoChefe` escondê-lo.
  - `Mover(segundos)`: um passo pelo `transform`, sem física, virado para onde anda. A cada 0,25 s de jogo (ou na hora, se a carne que ele buscava sumiu), escolhe o alvo: entre as carnes de `CristalColetavel.Ativos` com a definição *Carne*, ligadas, não coletadas e sem `QuedaDoItem`, a mais perto ao alcance pelo `AlvoDoChefe`, com o raio dele somado ao *Alcance Da Carne*. Uma carne com caminho só parcial pela malha é deixada de lado. Sem carne, o alvo é o Carniça. `CarneAlvo` diz a carne escolhida. Então calcula o caminho da malha de navegação (`NavMesh.CalculatePath`, com o `MalhaDeNavegacao.Filtro`) entre ele e o alvo, procurado na altura do chão do chefe (o centro do Carniça sobe com o tamanho), e guarda os cantos no chão em `Cantos`. O `CaminhoDoChefe.ProximoCanto` diz para qual canto ir; o passo vai até ele, sem passar, com o espaço livre da `MedidaDaCapsula.EspacoLivre` e sem folga (a malha já deixa o raio dele livre). Sem próximo canto (já no último trecho, sem malha ou sem caminho), anda em linha reta até o alvo: até o centro da carne, ou até o Carniça, parando na folga. Esse passo direto é o `PerseguicaoDoFaxineiro.Passo`, com o espaço livre do `MedidaDaCapsula.EspacoLivre` limitado à distância no chão entre as bordas: o Carniça pequeno cabe sob a base arredondada da cápsula, onde a medida não o vê. A velocidade vem multiplicada por `BarreiraDoJogador.FatorDeVelocidade`. Sem o Carniça ligado, não anda. `UltimoPasso` guarda o passo.
  - `Tocar()`: a folga e o alcance do `ToqueDoFaxineiro`. Durante um Bote, só o contato em que ele anda até o Carniça vai para `InvestidaDoJogador.TocarInimigo`. A reação é o `ToqueDoFaxineiro.Escolher` com o tamanho para comer infinito (nunca é comido); na batida, chama `CorpoDoJogador.ReceberBatida(direcao, DanoDoToque, DistanciaDoTranco)`. A direção é a do `ToqueDoFaxineiro.DirecaoDoTranco`, com o sentido de reserva pela frente dele.
  - `Comer()` (chamado no `Update` depois de andar): se a borda dele está a até o *Alcance Do Toque* do centro da carne alvo, desliga e destrói a carne e chama `VidaDoInimigo.Curar(VidaPorCarne)`.
  - Membros: no `Awake`, acha pelo nome os ossos da lista *Membros* no próprio objeto e nos filhos e guarda a escala de cada um (um osso que falta gera um aviso no Console; o pedaço cai, mas o desenho não muda). `AtualizarMembros()`, chamado a cada `LevouDano` e `Curou`, usa o `MembrosDoChefe`: para cada membro que caiu, cria o pedaço no grupo de itens do nível e o derruba com a `QuedaDoItem`, do osso até o chão, a *Distancia Do Pedaco* além da borda, para o lado do osso (ou à frente, se o osso estiver no meio). Se esse lugar não estiver livre (`LugarDosItens`), tenta outros 7 em volta, de 45° em 45°; sem nenhum livre, usa o primeiro. Para cada membro que voltou, devolve a escala do osso. `AplicarMembros()`, no `LateUpdate`, depois da animação, deixa com escala zero os ossos dos membros que faltam. `Membros` dá o `MembrosDoChefe`.
  - Quando a vida acaba (depois do último membro, que cai no `LevouDano`), desliga o colisor, para a animação de andar e derruba as *Carnes* numa roda de *Raio Das Carnes* (um lugar ocupado tenta a metade do raio e, por fim, o centro). Depois, `AvancarMorte(segundos)`, chamado no `Update`, gira o objeto para trás em volta do eixo lateral, até 90° em *Tempo Tombando*, e, no fim da `MorteDoChefe`, desliga os `Renderer`s e o `Animator` (`Sumiu`) e chama `ControladorDaPartida.VencerLuta()`, uma vez. O objeto continua ligado: quem o liga e desliga é a `ApresentacaoDoChefe`, que o mostra enquanto durar a luta.
  - Sem definição ou nível, ou com valores inválidos, registra um erro e se desliga.
- `CaminhoDoChefe` (classe estática, C# pura): `ProximoCanto(cantos, posicao, tolerancia)` acha o trecho do caminho mais perto do chefe e devolve o fim dele (ou o canto seguinte, se ele já estiver a até `tolerancia` desse fim). Devolve `null` com menos de 3 cantos ou quando o próximo canto é o último: aí o chefe vai direto. Lista nula ou tolerância negativa geram `ArgumentException`.
- `MalhaDeNavegacao` (`MonoBehaviour`, em `Assets/Scripts/Nivel/`, no objeto `Nivel` do Mercadinho): *Dados* (o `NavMeshData` gravado pelo montador). Ligado, põe a malha na navegação da Unity (`NavMesh.AddNavMeshData`); desligado, tira. Sem dados, registra um erro, e o chefe anda em linha reta. `Ligada` diz se a malha está na navegação; `TipoDoAgente` (0) e `Filtro` são os usados pelo chefe.
- `CarrinhoVaiEVem`: entre os colisores achados em volta da base nova (os mesmos dos faxineiros), um `ChefeDaArena` vivo com o centro à frente do movimento faz o carrinho voltar, sem batida.
- **Prefab** `Assets/Prefabs/ChefeTutorial.prefab`: variante do `VisualChefeTutorial`, com `CapsuleCollider` (raio 0,9 m, altura 3 m, centro em y = 1,55), `Rigidbody` cinemático sem gravidade, `VidaDoInimigo` (vida 3) e `ChefeDaArena` (*Definicao* `ChefeDaArena`, *Animador* o do `Modelo`). Na cena `Mercadinho`, a instância `ChefeTutorial` liga o *Nivel* ao objeto `Nivel`.

**Decisões técnicas:**
- A cápsula (1,8 m de largura) é mais fina que o desenho (2,26 a 2,48 m), para ele caber nas passagens de 2,1 m. Por isso, os braços e a barriga atravessam um pouco as peças.
- **Pedaços dos membros:** são a própria malha do modelo, recortada pelos ossos do membro (`CortadorDeMembros`), e não um modelo à parte. No chefe, o osso fica com escala zero, o que encolhe o membro até o ponto do osso; os vértices que também dependem do osso de cima ficam um pouco esticados. A escala é aplicada no `LateUpdate`, depois da animação, para valer mesmo que uma animação mexa na escala.
- **Sumir sem desligar o objeto:** a `ApresentacaoDoChefe` liga o chefe a cada quadro durante a luta, e a vitória só vem depois de ele sumir. Por isso, ele some apagando os desenhos.
- O chefe reaproveita as regras do toque e o passo da perseguição do faxineiro, que são puras, e só a medida da cápsula (`MedidaDaCapsula`), que antes ficava dentro do `Faxineiro`.
- **Malha de navegação sem `NavMeshSurface`:** o montador gera a malha com o `NavMeshBuilder` da Unity, a partir só da geometria fixa (o `Mercado` e os objetos `Nivel/Prateleiras`, `Nivel/Pecas` e `Nivel/Moveis`), e grava os dados no asset `Assets/Dados/Nivel/NavegacaoDoMercadinho`. O agente usado tem raio de 1 m (a cápsula de 0,9 m mais 0,1 m de margem, porque a malha chega até cerca de 0,09 m mais perto que o raio), altura de 3 m, degrau de 0,2 m e rampa de 30°, com células de 0,03 m: com células maiores, as portas do banheiro e da limpeza fecham. Assim não muda nenhuma configuração do projeto nem os assemblies. Os testes `NavegacaoDoMercadinhoTestes` conferem que o fundo, as três áreas menores e os 6 corredores têm caminho e que a malha fica a pelo menos o raio da cápsula das peças e paredes da planta.
- Ele não usa `NavMeshAgent`: o caminho só dá a direção, e o passo continua o mesmo, pelo `transform` e com a medida da cápsula, que para diante de faxineiros e carrinhos (que não estão na malha).
- Ele anda pelo `transform`, como o faxineiro. O `Rigidbody` cinemático, também como no faxineiro, marca o colisor como um corpo que se move, para a física não o tratar como cenário parado.

**Pedaços dos membros (ferramenta da Editor, em `Assets/Scripts/Ferramentas/`):**
- `RecorteDaMalha` (estático, C# puro): `Recortar(triangulos, ossoDeMaiorPeso, ossos, mapa, usados)` devolve os triângulos de uma submalha cujos três vértices têm um dos ossos como o de maior peso, com os vértices renumerados sem repetir (o mapa pode vir de outra submalha).
- `CortadorDeMembros` (só da Editor): `Cortar()` recorta, para cada membro de `Membros` (`BracoEsquerdo`/`l.arm.1`, `BracoDireito`/`r.arm` e `Cabeca`/`head`), a malha do `VisualChefeTutorial` pelos ossos do membro e dos filhos, na pose de origem, centrada, e a grava em `Assets/Terceiros/Lu1X-F34/MeatMonstrosity/Membros/Membro_<Nome>`. Cria ou atualiza a variante `Assets/Prefabs/Membro_<Nome>` e preenche a lista *Membros* do asset `ChefeDaArena`. Rodar de novo atualiza tudo no lugar, mantendo as referências. Precisa da definição `Assets/Dados/Cristais/MembroDoChefe` (com o efeito `EfeitoTamanhoMembro`, +1/3, *Experiencia* 4, *Atracao Do Ima* `Reduzida` e o cartaz `CartazMembroDoChefe`).

Para refazer os pedaços, com a Editor aberta e fora do Play Mode:
```powershell
unity command script eval --project-path . --code "return ColetorDeCristais.Ferramentas.CortadorDeMembros.Cortar();" --timeout 120
```

## Sangue
**Como funciona no jogo:** no Mercadinho, todo faxineiro que morre, pelo Bote ou comido, deixa uma **poça de sangue** no chão, nos pés dele, e um respingo na parede ou no móvel mais próximo. A do chefe faxineiro é maior. O Carniça sujo de sangue também mancha as paredes e os móveis. A Arena não tem faxineiros, então não tem sangue.
- **Tamanho:** **1,2 m** de largura. A do chefe, que tem o dobro da escala, tem **2,4 m**.
- **Formato:** a borda é irregular e varia até **15%** em volta do raio, com um formato diferente em cada poça.
- **Aparecer:** a poça cresce do zero ao tamanho em **0,5 s**, rápido no começo e devagar no fim, no tempo do jogo: para na pausa e nas ofertas.
- **União:** poças com até cerca de **0,5 m** entre as bordas se ligam por uma ponte de sangue, e as sobrepostas viram uma mancha só. Mais longe que isso, ficam separadas.
- **Duração:** as poças ficam a partida toda e passam de uma onda para a outra, até um faxineiro limpá-las. Recomeçar a partida recarrega a cena e limpa o chão.
- **Limpeza:** um faxineiro vivo, inclusive o chefe, limpa **0,5 m²** por segundo de cada poça que toca o corpo dele. A poça encolhe em volta do próprio centro e some ao chegar a zero. Parado sobre ela, ele limpa uma poça comum em cerca de **2,3 s** e a do chefe em cerca de **9 s**. A ronda dele não muda por causa do sangue. Os corpos não limpam, nem a própria poça. Na pausa e nas ofertas, não limpa.
- **Visual:** bordô (#5A0F14, a cor "Sangue" da paleta), rente ao chão e sem colisão. A borda é um pouco elevada e brilha com a luz principal, como um líquido, e a poça recebe as sombras.
- **Recarga do Bote:** enquanto o centro do Carniça está no sangue, numa poça ou numa ponte entre poças, a recarga do Bote passa **4×** mais rápido. Os 5 s viram 1,25 s se ele ficar o tempo todo no sangue, e a mínima de 0,5 s vira 0,125 s. Estar em várias poças dá o mesmo efeito. Só o centro conta: com só o corpo encostando na poça, nada muda. Ao sair, a recarga volta ao tempo normal de onde estava. O avanço do Bote não muda, e o ícone da HUD e o anel acompanham a recarga.
- **Escorregar:** com o centro do Carniça no sangue, a velocidade dele muda aos poucos, a até **6 m/s²**. Na velocidade base, ele leva cerca de 0,6 s (e 1 m) para parar e cerca de 1,2 s para dar meia-volta. Só o Carniça escorrega.
  - **Paredes e móveis:** bater neles tira a parte da velocidade que ia contra eles, e o Carniça desliza ao longo deles.
  - **Saindo:** fora do sangue, o controle volta a ser imediato.
  - **Bote e tranco:** não escorregam. Depois de um Bote ou de um tranco no sangue, o andar recomeça parado.
  - **Carga:** carregando o Bote no sangue, o Carniça desliza até parar.
  - **Pausa e ofertas:** ele para junto com o jogo e continua deslizando de onde estava.
- **Paredes e móveis:** o sangue chega a eles de dois jeitos, sempre com a cor e a borda irregular das poças. Só as superfícies quase verticais e sólidas mancham: o chão, os tampos, os carrinhos (que andam) e os inimigos, não.
  - **Respingo da morte:** se houver uma parede ou um móvel a até **1 m** do corpo do faxineiro que morre, o mais próximo ganha **uma mancha de 0,6 m** (1,2 m na do chefe), na altura do centro do corpo.
  - **Carniça sujo:** ele fica sujo enquanto está no sangue e por **3 s** depois de sair, no tempo do jogo. Sujo, ao bater numa parede ou num móvel, andando, no Bote ou empurrado, deixa no ponto da batida uma mancha de **0,8× a largura dele** (com o tamanho do momento). Só cria outra se não houver uma mancha dele ou de um respingo na mesma superfície a menos de **0,4 m** dali: raspando ao longo de uma parede, deixa uma mancha a cada 0,4 m.
  - **Duração:** as manchas ficam a partida toda, e os faxineiros não as limpam. Cabem **150**; com mais, a mais antiga some. Recomeçar a partida limpa as paredes.
- **Ricochete grátis:** quando o Bote bate num ponto de parede ou de móvel que já tem sangue, ele ricocheteia **sem gastar ricochete**, mesmo sem nenhum sobrando, mas **não recomeça a distância**: o resto do avanço segue na direção refletida, e o Bote sempre termina, mesmo entre duas paredes manchadas. Esse ricochete também não libera outro acerto no mesmo inimigo (ver "Investida").
  - Só vale a mancha que já existia quando o Bote começou. O Bote sujo que mancha uma parede limpa a trata como uma parede sem sangue, mesmo continuando a empurrá-la: ricocheteia gastando um ricochete ou, sem nenhum, para nela. A mancha que ele deixou vale a partir do próximo Bote, e um respingo que aparece durante um Bote também.
  - Carrinhos e inimigos nunca ficam sujos, então nunca dão ricochete grátis.

![Um faxineiro caído no salão norte, logo depois de morrer pelo Bote, sobre uma poça de sangue bordô de borda irregular, com a carne e o produto que ele derrubou em volta](docs/atualizacoes/poca-de-sangue-nova.png)

Os valores ficam no asset `Assets/Dados/Sangue/Sangue` (*Largura Da Poca* 1,2, *Variacao Da Borda* 0,15, *Folga Da Uniao* 0,5, *Tempo Para Espalhar* 0,5, *Ritmo Da Recarga Na Poca* 4, *Aceleracao Na Poca* 6, *Limpeza Por Segundo* 0,5, *Largura Do Respingo* 0,6, *Alcance Do Respingo* 1, *Tempo Sujo* 3, *Largura Da Mancha Do Carnica* 0,8, *Espaco Entre Manchas* 0,4 e *Maximo De Manchas* 150) e podem ser ajustados no Inspector. A largura vale para quem tem escala 1: quem é maior deixa uma poça maior. A cor e o brilho ficam no material `Assets/Materiais/SangueNoChao` (*Cor* #5A0F14, *Brilho* 0,8, *Dureza do brilho* 96, *Elevação da borda* 0,25, *Luz mínima* 0,8 e *Reflexo na borda* 0,08), e as das manchas, no material `Assets/Materiais/ManchaDeSangue` (*Cor* #5A0F14, *Brilho* 0,6, *Dureza do brilho* 64 e *Luz mínima* 0,8).

**Código** (`Assets/Scripts/Sangue/`, namespace `ColetorDeCristais.Sangue`):
- `ParametrosDoSangue` (struct, C# puro, testada em EditMode): a largura, a variação da borda, a folga da união, o tempo para espalhar e a limpeza por segundo (opcional, zero por padrão), validados. A largura e a folga precisam ser maiores que zero, a variação ir de 0 a menos de 0,5, e o tempo e a limpeza não serem negativos; senão, `ArgumentException`.
  - `Suporte` é até onde uma poça alcança, em raios. Ele é calculado para que, no meio de duas poças da largura padrão separadas pela folga da união, a soma das duas chegue exatamente ao limiar da borda: `s² = (m² − c) / (1 − c)`, com `m = 1 + folga / largura` e `c = 2^(−1/3)`.
  - `Valido` diz se o suporte passa de 1, o que os valores validados sempre garantem (`default` não é válido).
- `Poca` (C# puro): `Centro` (x e z do mundo), `Raio` (o atual, enquanto cresce), `RaioAlvo`, `Idade` e `Fases` (as três fases sorteadas que desenham a borda).
- `CampoDeSangue` (C# puro, testada em EditMode): as poças e o campo que as une.
  - `Criar(centro, escala, semente)` cria uma poça com raio alvo igual à metade da largura vezes a escala e as fases sorteadas pela semente. Com o tempo para espalhar zero, ela já nasce pronta. Cabem até `MaximoDePocas` (32); com o campo cheio, a mais antiga sai.
  - `Atualizar(segundos)` faz as poças crescerem pela curva `Espalhar(fracao) = 1 − (1 − fracao)²` e devolve se algum raio mudou.
  - `Campo(ponto)`: cada poça contribui com `g(x) = (1 − x² / s²)³`, em que `x` é a distância ao centro em raios e `s`, o suporte. A borda irregular entra no limiar, e não no alcance: `Ruido(angulo, fases) = 0,5·sen(3θ + f1) + 0,3·sen(5θ + f2) + 0,2·sen(7θ + f3)` é somado com o peso da contribuição de cada poça, e o campo é a soma das contribuições dividida por `g(1 + variação × ruído médio)`. `Contem(ponto)` é o campo chegar a 1.
  - `Limpar(ponto, area, alcance)` tira `area` m² de cada poça cujo círculo de agora (`Raio`) chega a menos de `alcance` do ponto (zero por padrão: só o ponto). A área sai do tamanho final (`RaioAlvo`), o raio de agora não passa dele, e a poça que chega a zero sai do campo. Uma poça que ainda não apareceu (raio zero) não muda. Devolve se alguma poça mudou ou saiu.
  - Valores inválidos geram `ArgumentException`.
- `DefinicaoSangue` (ScriptableObject, menu *Create > Coletor de Cristais > Definição de Sangue*): *Largura Da Poca*, *Variacao Da Borda*, *Folga Da Uniao*, *Tempo Para Espalhar*, *Ritmo Da Recarga Na Poca*, *Aceleracao Na Poca* e *Limpeza Por Segundo*. `Parametros` devolve os valores das poças, validados.
- `SangueNoChao` (`MonoBehaviour`, exige `MeshFilter` e `MeshRenderer`; no objeto `Nivel/Sangue` do Mercadinho): *Definicao*, *Area* (x e z do mundo) e *Altura* (do plano, no mundo).
  - No `Awake`, cria o `Campo` e monta um plano que cobre a área, na altura dada. A malha é criada por código e não é salva com a cena.
  - `CriarPoca(posicao, escala, semente)` cria uma poça, que começa a crescer na hora. Uma escala inválida (zero, negativa ou não finita) conta como 1. `Contem(posicao)` diz se há sangue sob uma posição do mundo.
  - `Limpar(posicao, segundos, alcance)` chama o `Campo.Limpar` com a área de `LimpezaPorSegundo × segundos`. Um tempo ou um alcance negativos ou não finitos geram `ArgumentException`.
  - As poças vão para o material por um `MaterialPropertyBlock`, só quando mudam (uma nova, uma que cresceu ou uma que foi limpa). Sem poças, o desenho fica desligado.
  - Sem definição, com a área inválida ou com valores inválidos, registra um erro e se desliga: `CriarPoca` devolve nulo, e `Contem`, `false`.
- `RecargaNaPoca` (estática, C# puro, testada em EditMode): `CriarModificador(ritmo, origem)` devolve o modificador percentual multiplicativo que multiplica o ritmo da recarga pelo valor dado (fração `ritmo − 1`). Um ritmo zero, negativo ou não finito gera `ArgumentException`.
- `ManchaDeSangue` (C# puro): uma mancha de parede, criada pelo `ManchasDeSangue`: `Ordem` (a ordem de criação, a partir de zero), `Superficie` (no jogo, o colisor), `Ponto`, `Normal` (de comprimento 1), `Raio`, `Fases` da borda e a base do plano dela (`Tangente`, horizontal, e `Bitangente`).
- `ManchasDeSangue` (C# puro, testada em EditMode): as manchas, da mais antiga para a mais nova, com `Maximo` e `VariacaoDaBorda` (de 0 a menos de 0,5) validados no construtor.
  - `Adicionar(superficie, ponto, normal, raio, semente, espacoMinimo, out removida)` devolve nulo se houver outra mancha da mesma superfície a menos do espaço mínimo do ponto. Com a lista cheia, tira a mais antiga e a devolve em `removida`. As fases vêm de `CampoDeSangue.SortearFases(semente)`.
  - `Criadas` conta as manchas já criadas, inclusive as que saíram, e é a `Ordem` da próxima.
  - `TemManchaEm(superficie, ponto, criadasAntes)` olha só as manchas da mesma superfície e, com `criadasAntes`, só as de `Ordem` menor (por padrão, todas). `Contem(mancha, ponto)` exige o ponto a até `EspessuraMaxima` (0,1 m) do plano da mancha e, no plano, dentro de `raio × (1 + variação × Ruido(ângulo, fases))`, o ângulo medido pela tangente e pela bitangente: a mesma borda do shader.
  - `Base(normal)` dá a tangente (`up × normal`; com a normal vertical, o x do mundo) e a bitangente (`normal × tangente`).
  - Valores inválidos geram `ArgumentException` (superfície nula: `ArgumentNullException`).
- `MarcasDeSangue` (`MonoBehaviour`; no objeto `Nivel/Manchas` do Mercadinho): *Definicao* e *Material*. No `Awake`, cria as `Manchas` com *Maximo De Manchas* e a variação da borda da definição, e confere os valores das manchas. A semente de cada borda vem do `Sorteio` do `ControladorDoNivel` no pai.
  - `PodeManchar(colisor, normal)` (estático): só um colisor ligado, ativo, que não seja gatilho, com o y da normal até `NormalVerticalMaxima` (0,3) e sem `VidaDoInimigo`, `CarrinhoVaiEVem` ou `CharacterController` nele ou num pai.
  - `Manchar(superficie, ponto, normal, largura, espacoMinimo)` põe a mancha (raio = metade da largura) e cria o desenho: um quadrado filho deste objeto, a `Afastamento` (2 mm) da superfície, virado para fora dela (o x pela tangente e o y pela bitangente), com o lado de `raio × (1 + variação)`, sem projetar sombra. As fases e a variação vão por um `MaterialPropertyBlock`. Quando a mais antiga sai, o desenho dela é destruído. Devolve nulo se a superfície não pode ser manchada, se havia outra mancha perto demais ou com valores inválidos.
  - `TemManchaEm(colisor, ponto, criadasAntes)` e `Criadas` repassam os das `Manchas` (falso e zero desligado). `DesenhoDe(mancha)` serve para testes pela CLI.
  - Sem definição, sem material ou com valores inválidos, registra um erro e se desliga: `Manchar` não faz nada.
- Shader `Assets/Shaders/ManchaDeSangue.shader` (`ColetorDeCristais/ManchaDeSangue`, URP, transparente, sem escrever profundidade, sem descartar o verso): no quadrado, com o uv de -1 a 1, recorta fora de `1 + variação × ruído` (em raios), com a borda suavizada. A cor segue a do chão, com a luz difusa, a ambiente e o brilho da luz principal, e recebe as sombras.
- `SangueDoJogador` (`MonoBehaviour`, exige `InvestidaDoJogador` e `MovimentoDoJogador`; no `Jogador` do Mercadinho): *Sangue* (o `SangueNoChao` do nível) e *Marcas* (as `MarcasDeSangue` do nível; sem elas, o Carniça sujo não mancha nada).
  - A cada quadro, `Conferir()` (público para testes pela CLI) pergunta ao `SangueNoChao` se há sangue sob o centro do Carniça (`Contem(transform.position)`). Quando isso muda, põe ou tira um modificador só no `InvestidaDoJogador.RitmoDaRecarga` e liga ou desliga o `MovimentoDoJogador.Escorregar`. `NoSangue` diz o resultado da última conferência.
  - No sangue, enquanto o `CorpoDoJogador` está num tranco, chama `MovimentoDoJogador.ZerarVelocidade()`.
  - O ritmo e a aceleração vêm da definição do `SangueNoChao`. Desligado, tira os dois efeitos.
  - **Sujo:** `Sujo` é estar no sangue ou ainda ter sujeira. A cada quadro, depois do `Conferir`, `Secar(segundos)` põe a sujeira em *Tempo Sujo* no sangue e a diminui fora dele.
  - **Ricochete grátis:** no `Awake`, liga o `InvestidaDoJogador.ParedeEnsanguentada` ao `ManchadaAntesDoBote(colisor, ponto)`. No `LateUpdate`, depois do `Manchar`, se não houver Bote em andamento, guarda quantas manchas as *Marcas* já criaram (`Criadas`). O `ManchadaAntesDoBote` só olha as manchas criadas antes dessa contagem; assim, as que aparecem durante um Bote só valem no próximo. `TemManchaEm(colisor, ponto)` olha todas. Os dois são falsos sem *Marcas*.
  - **Manchas:** o `OnControllerColliderHit` chama `Tocar(colisor, ponto, normal)`, que guarda a batida se o Carniça estiver sujo e `MarcasDeSangue.PodeManchar` aceitar. No `LateUpdate`, `Manchar()` transforma as batidas guardadas em manchas de *Largura Da Mancha Do Carnica* × a largura dele (o diâmetro do `CharacterController` vezes a escala), com *Espaco Entre Manchas*. `ToquesGuardados` diz quantas esperam. Desligado, descarta as batidas guardadas.
  - Sem *Sangue*, sem definição nele ou com o ritmo ou a aceleração inválidos, registra um erro e se desliga.
- Shader `Assets/Shaders/SangueNoChao.shader` (`ColetorDeCristais/SangueNoChao`, URP, transparente, sem escrever profundidade): faz a mesma conta do `CampoDeSangue.Campo` em cada pixel, com até 32 poças, e recorta onde o campo fica abaixo de 1, com a borda suavizada.
  - **Menisco:** a superfície sobe quando o campo vai de 1 a 1,25 e fica plana por dentro. A normal sai dessa inclinação.
  - **Cor:** a cor vezes a luz mínima, a luz difusa e um pouco da luz ambiente, mais o brilho especular da luz principal e um reflexo fino na borda. Recebe as sombras da luz principal e não projeta sombra.
- A poça e o respingo são criados, e a poça é limpa, pelo `SangueDoFaxineiro` (ver "Faxineiro").

**Como foi montado na Editor:** o `MontadorDoMercadinho` cria o objeto `Nivel/Sangue` com o `SangueNoChao` (o asset `Sangue`, a área dos limites da câmera da planta e a altura de 0,01 m) e o desenho com o material `SangueNoChao`, sem projetar sombra e desligado até a primeira poça. Também cria o objeto `Nivel/Manchas`, vazio, com as `MarcasDeSangue` (o asset `Sangue` e o material `ManchaDeSangue`). O `Jogador` ganha o `SangueDoJogador`, ligado a esse sangue e a essas manchas. Os prefabs `Faxineiro` e `FaxineiroChefe` têm o `SangueDoFaxineiro`.

![Várias poças no salão norte: duas a menos de 0,5 m uma da outra, ligadas por uma ponte de sangue, e outras mais afastadas, separadas](docs/atualizacoes/pocas-de-sangue-unidas.png)

![Um faxineiro parado sobre uma poça de sangue já menor, que ele está limpando, ao lado de outra poça intacta](docs/atualizacoes/faxineiro-limpando-poca.png)

![As geladeiras do fundo do salão norte com manchas de sangue nas portas, deixadas pelo Carniça sujo raspando nelas, e a poça grande na frente delas](docs/atualizacoes/paredes-com-sangue.png)

**Decisões técnicas:**
- O sangue é um plano só, com um shader que soma as poças, e não uma malha por poça. Assim, a união das poças próximas sai da própria conta, sem juntar malhas, e a borda irregular acompanha a ponte.
- A borda irregular entra no limiar, e não no alcance de cada poça. Com o ruído no alcance, ele encolhia a ponte entre duas poças, e elas não se uniam na folga da união.
- O C# e o shader usam a mesma conta, então `Contem` vale onde o sangue aparece na tela. Quem precisar saber se um ponto tem sangue usa `Contem`.
- O plano fica 1 cm acima do piso, cujo topo está em y = 0. Ele não escreve profundidade e é desenhado antes dos outros transparentes (fila `Transparent-10`).
- A largura da poça fica na `DefinicaoSangue`, e não na do faxineiro: o tamanho vem da escala de quem morre, então o chefe não precisa de um valor próprio.
- O sangue acelera a recarga por um ritmo, e não tirando segundos do atributo `Recarga`: o ritmo vale a cada quadro, inclusive numa recarga já começada, e para quando o Carniça sai. O `Recarga` só é lido no começo de cada investida.
- O escorregar fica no `MovimentoDoJogador`, que guarda a velocidade do andar; quem sabe do sangue é o `SangueDoJogador`. Assim, o movimento não depende do sangue, e outro chão escorregadio usaria o mesmo `Escorregar`.
- O Bote suspende o movimento, e a suspensão zera a velocidade do andar: depois do Bote, o andar recomeça parado, sem herdar a velocidade do avanço. O tranco não suspende o movimento, por isso o `SangueDoJogador` zera a velocidade enquanto ele dura.
- A limpeza tira área, e não raio: o tempo para limpar acompanha o tamanho da poça, e a do chefe, com quatro vezes a área, leva quatro vezes mais. A área sai do tamanho final, para uma poça limpa enquanto espalha não voltar a crescer até o tamanho cheio.
- A limpeza conta o corpo do faxineiro, e não só o centro. A poça encolhe em volta do próprio centro: com só o centro, um faxineiro parado fora dele deixaria um resto do tamanho da distância até ele, sem nunca terminar. A conta usa o círculo de cada poça, e não o campo com a borda irregular, que só serve para o desenho e o `Contem`.
- As manchas das paredes são quadrados colados no colisor, e não o *Decal* da URP, que exigiria mudar as configurações da URP. Nas paredes, o colisor coincide com o desenho. Num móvel com o colisor maior que o modelo, a mancha pode ficar um pouco à frente dele.
- As batidas do Carniça só viram manchas no fim do quadro. Assim, quem trata uma batida no mesmo quadro, como o Bote, vê a parede como ela estava antes dela.
- O limite de 32 poças é o tamanho da lista do shader. Uma partida tem no máximo 16 faxineiros mortos (15 do reaparecimento e o chefe).

## Ímã
**Como funciona no jogo:** o ímã é a primeira habilidade passiva. Ele começa bloqueado e é liberado, até o fim da partida, ao pegar a rosquinha. Depois disso, sem botão, os itens perto do personagem são puxados até ele e coletados normalmente (pelo mesmo trigger de sempre). Cada tipo de item tem um nível de atração (`AtracaoDoIma` na definição):

| Nível | Raio | Velocidade (borda → junto do jogador) | Itens |
|---|---|---|---|
| `Completa` | 3 m | 1,5 → 6 m/s | Cristais de experiência |
| `Reduzida` | 1 m | 0,5 → 2 m/s | Carne, carne estragada, peixe, coxa e os produtos derrubados |
| `Nenhuma` | — | — | Itens que liberam habilidades: café, rosquinha |

- **Distância:** medida no chão (a altura não conta), do centro do personagem ao centro do item.
- **Queijo** (só nas ofertas): soma 0,5 m ao raio da atração `Reduzida`, para sempre. O raio dos cristais de experiência não muda.
- **Aceleração:** o item começa na borda do raio a 25% da velocidade e acelera em linha reta até a velocidade cheia junto do personagem. O item é coletado quando encosta no personagem: a 0,5 m (o trigger do item) mais o raio do personagem, ou seja, cerca de 0,67 m do centro no tamanho inicial (1/3) e 1 m no tamanho 1. No tamanho 1, com o personagem parado, um cristal de experiência que entra pela borda é coletado em cerca de 0,75 s (sem a coleta, chegaria ao centro em cerca de 0,9 s).
- **Nível reduzido:** no tamanho 1, a coleta já acontece a cerca de 1 m, então o raio de 1 m quase não aparece: o item é coletado praticamente ao entrar no raio. Num personagem menor, o puxão reduzido aparece nos últimos centímetros.
- **Caminho:** o item anda em linha reta no chão, mantendo a altura. Só é puxado se nada sólido estiver entre ele e o personagem (verificado a cada quadro, na altura do item), então não atravessa paredes nem obstáculos: fica parado até o caminho ficar livre.
- Ainda não há efeito visual do ímã nem indicação na tela de que ele foi liberado.

Os valores ficam no asset `Assets/Dados/Habilidades/Ima` e podem ser ajustados no Inspector.

**Código** (`Assets/Scripts/Habilidades/`):
- `ParametrosDeIma` (struct, C# puro): `Raio` (> 0), `VelocidadeMaxima` (> 0, junto do jogador) e `FracaoNaBorda` (0 a 1; 1 = velocidade constante), validados no construtor (`ArgumentException`).
- `Ima` (C# puro, testado em EditMode):
  - `Liberar()` e `Liberada`.
  - `TentarCalcularPuxao(coletado, atracao, completa, reduzida, item, jogador, deltaTempo, out novaPosicao)`: decide se um item é puxado neste quadro e calcula para onde. Não puxa com o ímã bloqueado, item já coletado, item sem definição (`atracao` nula), nível `Nenhuma` ou fora do raio do nível. O caminho livre (paredes) fica com quem chama.
  - `TentarObterParametros(atracao, completa, reduzida, out parametros)` (estático): escolhe os valores do nível, ou `false` para `Nenhuma`.
  - `DistanciaHorizontal`, `EstaNoAlcance(item, jogador, parametros)` (na borda conta) e `Velocidade(distancia, parametros)`: `vMax × (f + (1 - f) × (1 - d / R))`.
  - `DistanciaApos(distancia, deltaTempo, parametros)`: resolve o movimento de forma exata (`d(t) = c - (c - d0) × e^(k t)`, com `k = vMax × (1 - f) / R` e `c = R / (1 - f)`; com `f = 1`, `d0 - vMax × t`). Por isso o caminho não depende da taxa de quadros, e a distância nunca fica negativa.
  - `CalcularNovaPosicao(item, jogador, parametros, deltaTempo)`: a nova posição do item, em linha reta no chão na direção do jogador, mantendo a altura e sem passar do jogador. Fora do raio, não mexe.
  - Valores não finitos ou tempo negativo geram `ArgumentException`.
- `DefinicaoIma` (ScriptableObject, menu *Create > Coletor de Cristais > Definição de Ímã*): *Raio Completo* 3, *Velocidade Completa* 6, *Raio Reduzido* 1, *Velocidade Reduzida* 2 e *Fracao Na Borda* 0,25. `ParametrosCompletos` e `ParametrosReduzidos` montam os `ParametrosDeIma` de cada nível; `TentarObterParametros(atracao, out parametros)` devolve os do nível pedido (escolha do `Ima`), ou `false` para `Nenhuma`.
- `ImaDoJogador` (`MonoBehaviour`, no `Jogador`): depois de liberado, percorre `CristalColetavel.Ativos` a cada quadro e pergunta a `Ima.TentarCalcularPuxao` se cada cristal é puxado e para onde. Antes de mover, faz um `Physics.Linecast` do cristal até o jogador, na altura do cristal, ignorando triggers: se acertar algo que não seja o próprio jogador, o cristal não se mexe naquele quadro. `Liberar()` é chamado pelo efeito da rosquinha. `RaioReduzido` é um `Atributo`, e `ParametrosReduzidos` junta os bônus dele aos valores do asset, que não muda.

**Decisões técnicas:**
- O nível de atração fica na definição do cristal, e os valores de cada nível ficam num asset só. Um tipo novo de item escolhe o nível sem código novo.
- O cristal se move pelo `transform` (o trigger é estático, sem `Rigidbody`). A coleta pelo trigger foi verificada em Play Mode com o personagem parado e o cristal chegando até ele.

**Como foi montado na Editor:**
1. **Valores:** em `Assets/Dados/Habilidades`, *Create > Coletor de Cristais > Definição de Ímã* (`Ima`), com os valores padrão.
2. **Jogador:** adicione `Ima Do Jogador` ao `Jogador` e, em *Definicao*, escolha o asset `Ima`.
3. **Itens:** a rosquinha, os cristais de experiência e os níveis de atração (passos 8 a 10 de "Cristais coletáveis").

## Partida, ondas e chefes
**Como funciona no jogo:**
- **Ondas:** o Mercadinho tem **3 ondas de 150 s**, e a Arena, **3 de 120 s**. O cronômetro é regressivo e aparece no topo da tela, junto com a onda (ex.: "Onda 1/3   1:54"). O objetivo é sobreviver até o tempo acabar.
- **Fim da onda durante um Bote:** no Mercadinho e na Arena, a onda acaba na hora, e o Bote para. Num nível com vão (hoje, nenhum tem), ela espera: o cronômetro fica em 0:00, e a onda só acaba quando o Bote terminar, com os ricochetes. Até lá, o Carniça ainda coleta itens e pode perder. Se o Bote terminar sobre o vão, ele cai e perde nessa mesma onda. O fim antecipado também espera.
- **Chefes:** quando o tempo de uma onda acaba, vem o **chefe da onda**; na 3ª onda, no lugar dele, vem o **chefe da arena**.
  - **Luta com o chefe** (no fim das ondas 1 e 3 do Mercadinho): o chefe luta, e o jogo continua como numa onda, com o cronômetro parado em 0:00 e sem mensagem. Na onda 1, é o chefe faxineiro, que entra em cena (ver "Faxineiro"), e a próxima onda começa quando ele morre.
  - **Luta com o chefe da arena** (na onda 3 do Mercadinho): antes da luta, vem uma apresentação de 2,1 s, com o jogo parado: a câmera vai até ele, mostra "Chefe da arena!" e volta ao Carniça, e a tecla não pula. Depois, a luta começa sozinha, e vencê-la leva à vitória (ver "Chefe da arena").
  - **Os outros chefes ainda não lutam** (no Mercadinho, o da onda 2; na Arena, todos): no Mercadinho, o chefe aparece parado (ver abaixo), sem andar e sem dano; aparece a mensagem "Chefe da onda N!" ou "Chefe da arena!", e **qualquer tecla** (ou botão) conta como chefe derrotado.
- **Fim antecipado (opcional, desligado nas duas cenas):** com *Encerrar Ao Coletar Tudo* ligado na `DefinicaoPartida`, coletar todos os itens que contam encerra a onda na hora, e vem o chefe. Contam os itens no chão fora das áreas ignoradas do nível (o Mercadinho não tem nenhuma): os colocados na cena, os produtos já derrubados das peças e a carne estragada. Peças ainda não batidas não contam. Um item caindo conta pelo lugar onde vai parar: se for numa área ignorada, não conta em nenhum momento.
- **Próxima onda:** depois do chefe da onda, começa a próxima onda, com o tempo cheio. O jogador fica onde está e mantém as habilidades liberadas e os bônus. Os itens que sobraram ficam na arena, e entram itens novos em posições sorteadas:
  - as mesmas comidas da primeira onda: 1 carne, 2 peixes e 2 coxas;
  - os cristais de experiência dobram a cada onda: 4 na primeira (os da cena), 8 na segunda, 16 na terceira;
  - um item de habilidade, café ou rosquinha, sorteado. No Mercadinho, se o Faro já estiver liberado quando a onda começa, vem um **café**, sem sorteio: outra rosquinha não mudaria nada, mas outro café dobra os ricochetes. Se o Faro for liberado durante a onda, o item que já entrou não muda. Na Arena, o item é sempre sorteado.
- **Posições sorteadas:** a pelo menos 1,5 m do jogador, dos itens que sobraram e uns dos outros. Na Arena, dentro da área de -8 a 8 m (2 m das paredes). No Mercadinho, no salão, na área dos funcionários, no banheiro e na limpeza, longe das peças, dos móveis e das paredes (ver "Mercadinho"). Se a área estiver cheia, entram menos itens (um aviso vai para o Console). Na ordem de prioridade: o item de habilidade, as comidas e por último os cristais. Com esses valores, cabem cerca de 80 itens na Arena ao mesmo tempo: numa 3ª onda sem nada coletado antes, entram os 22 itens novos e ficam 46 na arena.
- **Escolha de oferta:** uma escolha pendente vem antes do fim da onda, tanto pelo tempo quanto pela coleta do último item. Se o Carniça for derrotado no mesmo instante, a derrota prevalece e o painel fecha (ver "Experiência e evolução").
- **Pausa:** com a pausa aberta, o tempo não passa e a onda não acaba. Se o Carniça for derrotado no mesmo instante, a pausa fecha e a derrota vale (ver "Avisos de itens e pausa").
- **Vitória:** derrotar o chefe da arena mostra "Arena concluída!". Ainda não há outra arena.
- **Derrota:** acontece quando o tamanho do jogador fica abaixo do mínimo (ver "Corpo e tamanho") ou, num nível com vão (hoje, nenhum tem), quando ele cai. Aparece "Derrota".
- **Na luta com o chefe**, tudo funciona como numa onda: o Carniça anda, usa as habilidades, coleta e leva dano; as ofertas, a pausa, os cartazes, os carrinhos e os inimigos também. No resto do README, "fora de uma onda" quer dizer a vez de um chefe que não luta, a vitória ou a derrota.
- **Fora de uma onda** (chefe que não luta, vitória ou derrota), o jogador fica parado: não anda, não usa a investida, o ímã não puxa e nada é coletado. Uma investida em andamento para ali (a recarga continua); num nível com vão, isso só acontece na derrota, porque a onda espera o Bote terminar. Um item que estiver encostado no personagem é coletado quando a onda seguinte começa. Os efeitos temporários (ex.: os 5 s da coxa) também param de contar.
- **Recomeçar:** depois da vitória ou da derrota, qualquer tecla recomeça a arena do zero (a cena é recarregada).
- Depois de cada mudança de fase, as teclas são ignoradas por 0,5 s, para a mensagem não ser pulada sem querer; a instrução "Aperte qualquer tecla" só aparece depois disso.

Os valores ficam em assets de `Assets/Dados/Partida` e podem ser ajustados no Inspector. Cada cena tem o seu: o `PartidaDoMercadinho`, no Mercadinho, e o `Partida`, na Arena. Mudar um não muda o outro. Hoje, três coisas são diferentes: a duração da onda (150 s no Mercadinho e 120 s na Arena), o item que entra com o Faro já liberado (café no Mercadinho e sorteio na Arena) e a luta com o chefe (na onda 1 do Mercadinho; nenhuma na Arena). O `PartidaTutorial` (igual ao `Partida`, com *Quantidade De Ondas* 1 e *Encerrar Ao Coletar Tudo* ligado) só é usado em testes.

**Código** (`Assets/Scripts/Partida/`):
- `ParametrosDaPartida` (struct): `DuracaoDaOnda` (> 0), `QuantidadeDeOndas` (≥ 1), `OndasComLuta` (de 1 à última, sem repetir; nula é nenhuma; a última é a luta com o chefe da arena) e `TempoDeApresentacao` (≥ 0, zero por padrão), validados no construtor (`ArgumentException`). `TemLuta(onda)` diz se o chefe da onda luta.
- `EstadoDaPartida` (enum): `EmOnda`, `ChefeDaOnda`, `ChefeDaArena` (espera a tecla ou, se o chefe for lutar, a apresentação), `Vitoria`, `Derrota` e `LutaComChefe`.
- `CicloDaPartida` (C# puro, testado em EditMode): `Onda`, `TempoRestante`, `Estado`, `EmOnda`, `EmChefe` (a vez de um chefe fora da luta, com o jogo parado), `EmLuta`, `EmLutaDaArena` (a luta da última onda), `EmApresentacao`, `ApresentacaoRestante`, `EmJogo` (na onda ou na luta) e `Encerrada`.
  - **Luta com o chefe da arena:** numa última onda com luta, o fim do tempo leva ao `ChefeDaArena` em apresentação (`EmApresentacao`) por `TempoDeApresentacao` segundos. `AvancarApresentacao(deltaTempo)` desconta o tempo e, no fim, começa a luta sozinho (devolve `true` nesse passo). Com o tempo zero, a luta começa na hora. Na apresentação, `DerrotarChefe()` não faz nada; vencer a luta da arena leva à vitória.
  - `Atualizar(deltaTempo, segurarOFim = false)`: o cronômetro só corre durante a onda e não fica negativo; devolve `true` no passo em que a onda acaba (a fase vira chefe, ou luta numa onda com luta). Com `segurarOFim`, o tempo chega a zero, mas a onda só acaba na primeira chamada sem ele. O fim do tempo não depende da taxa de quadros.
  - `EncerrarOnda()`: durante a onda, zera o tempo e passa para o chefe, pela mesma regra do fim do tempo; devolve `false` fora de uma onda.
  - `DerrotarChefe()`: depois do chefe da onda ou da luta, começa a próxima onda (tempo cheio); depois do chefe da arena, a vitória.
  - `DerrotarJogador()`: derrota, a partir de qualquer fase em jogo. Depois do fim, nada muda o estado.
  - `Reiniciar()`: onda 1 com o tempo cheio.
  - `FormatarTempo(segundos)` (estático): "m:ss", arredondando para cima (no início, "2:30" no Mercadinho e "2:00" na Arena; "0:00" só quando acabou).
- `ComposicaoDaOnda` (estática, C# pura): `CristaisDeExperiencia(onda, naPrimeiraOnda)` (dobra a cada onda), `TrazItensNovos(onda)` (só a partir da 2ª), `SorteiaItemDeHabilidade(imaLiberado, temItemComImaLiberado)` (só não sorteia com o ímã liberado e um item para esse caso) e `SortearItemDeHabilidade(quantidade, sorteio)`.
- `GeradorDePosicoes` (estático, C# puro): `Gerar(quantidade, limite, jogador, ocupadas, distanciaMinima, sorteio, tentativasPorPosicao, proibidas)` sorteia posições no chão respeitando a área, as distâncias e as áreas proibidas do nível (retângulos `Retangulo`; os inválidos são ignorados); com a área cheia, devolve menos posições. `limite` é metade do lado de um quadrado em volta do centro (`Quadrado(limite)`). Outra versão recebe no lugar dele uma `area` (`Retangulo`) e, no fim, a `folga` até as áreas proibidas. Tentativas por posição: `TentativasNoQuadrado` (100, o padrão) e `TentativasNaAreaDoNivel` (1.000). Com a mesma semente, o resultado é o mesmo.
- `RegraDoFimAntecipado` (estática, C# pura): `TudoColetado(posicoes, itensCaindo, ignoradas)` diz se não falta nenhum item fora das áreas ignoradas (retângulos `Retangulo`; os inválidos são ignorados). Com algum item caindo, devolve `false`. `ItensQueFaltam(posicoes, itensCaindo, ignoradas)` conta os itens fora das áreas ignoradas mais os que estão caindo (mostrado na HUD); `TudoColetado` é essa contagem igual a zero.
- `DefinicaoPartida` (ScriptableObject, menu *Create > Coletor de Cristais > Definição de Partida*): *Duracao Da Onda* 120 (150 no `PartidaDoMercadinho`), *Quantidade De Ondas* 3, *Espera Antes De Continuar* 0,5, *Cristais De Experiencia Na Primeira Onda* 4, *Prefab De Experiencia* (`Cristal_Experiencia`), *Comidas Por Onda* (`Comida_Carne`, `Comida_Peixe` ×2, `Comida_Coxa` ×2), *Itens De Habilidade* (`Comida_Cafe`, `Comida_Rosquinha`), *Item Com Ima Liberado* (vazio, sempre sorteia; `Comida_Cafe` no `PartidaDoMercadinho`), *Ondas Com Luta* (vazia; 1 e 3 no `PartidaDoMercadinho`), *Tempo De Apresentacao* 0 (2,1 no `PartidaDoMercadinho`; os segundos da apresentação do chefe da arena antes da luta, contando a ida da câmera até ele), *Limite Da Area* 8 (só vale quando o nível não tem área própria), *Distancia Minima* 1,5, *Altura Dos Itens* 0,8 e *Encerrar Ao Coletar Tudo* (desligado; ligado no `PartidaTutorial`).
- `ControladorDaPartida` (`MonoBehaviour`, no objeto `Partida`): corre o cronômetro com `Time.deltaTime`, liga e desliga os componentes do jogador (`MovimentoDoJogador`, `InvestidaDoJogador`, `ImaDoJogador`, `ColetorDoJogador`, `CorpoDoJogador` e, se houver, `BarreiraDoJogador`) e, fora de uma onda, escuta qualquer tecla (`InputSystem.onAnyButtonPress`). Quando a onda acaba numa luta, não desliga nada nem escuta a tecla, e o tempo não passa; `VencerLuta()`, chamado por quem traz o chefe quando ele morre, começa a próxima onda com os itens novos ou, na luta com o chefe da arena, leva à vitória, como a tecla (devolve `false` fora de uma luta). Na apresentação do chefe da arena, desliga os componentes do jogador sem escutar a tecla, chama `Ciclo.AvancarApresentacao(Time.deltaTime)` a cada quadro e, quando a luta começa, liga os componentes de novo. `AguardandoTecla` é falso na luta e na apresentação. `Continuar()` faz o que a tecla faz (público para testes pela CLI; sem efeito na onda e na luta); `DerrotarJogador()` registra a derrota (chamado pela queda num vão e pelo `CorpoDoJogador`, quando o tamanho fica abaixo do mínimo). Coloca os itens novos com `Instantiate` dentro do objeto `Cristais`. Para o item de habilidade, lê o estado do ímã (`ImaDoJogador.Ima.Liberada`), porque o componente fica desligado entre as ondas. Assim, vale qualquer forma de liberar o Faro. Com um *Nivel* (`DefinicaoNivel`, opcional, lido por `Nivel`), eles usam a *Area Dos Itens Novos* (se for válida) e a *Folga Dos Itens Novos* do nível e não entram nos vãos nem nas áreas sem itens dele. Com *Encerrar Ao Coletar Tudo*, a cada quadro da onda junta as posições dos `CristalColetavel.Ativos` ainda não coletados com o `Destino` dos itens de `QuedaDoItem.Caindo` e, se a `RegraDoFimAntecipado` disser que não falta nada (com as *Areas Fora Do Fim Antecipado* do nível), chama `Ciclo.EncerrarOnda()`. Como os itens caindo já entram pelo destino, o `itensCaindo` passado à regra é 0. A contagem fica em `ItensQueFaltam` (-1 sem fim antecipado), lida pela HUD; `Jogador` expõe o jogador da partida. Se a `EscolhaDeEvolucao` estiver com `SegurandoAPartida` ou a `PausaDaPartida` estiver `Aberta` (as duas são opcionais e ficam no mesmo objeto), o tempo não passa e a onda não acaba, mas a contagem continua atualizada. Com um *Nivel*, também passa o resultado de `RegraDeQueda.SeguraOFimDaOnda` para `Ciclo.Atualizar` e não chama `Ciclo.EncerrarOnda()` enquanto ele for verdadeiro. Valores inválidos no asset registram um erro e desligam o componente.
- A interface (cronômetro, mensagem da fase, contador de itens e habilidades) fica na `HudDaPartida`, também no objeto `Partida` (ver "HUD").
- `ApresentacaoDoChefe` (`MonoBehaviour`, no objeto `Partida` do Mercadinho, exige `ControladorDaPartida`): no `Awake`, desliga o objeto do campo *Chefe*; no `LateUpdate`, o liga só enquanto `DeveAparecer(ciclo)` (estático, testado) for verdadeiro: na vez de um chefe (`CicloDaPartida.EmChefe`, inclusive a apresentação) e na luta com o chefe da arena (`EmLutaDaArena`). Na luta com o chefe de outra onda, que o nível traz, ele não aparece. `CameraVaiAteOChefe(ciclo)` (estático, testado) diz quando a câmera vai até ele: só na vez dele, e não na luta. Ligar o objeto reinicia o `Animator` no estado `Parado`. Na vitória (depois da tecla) ou na derrota, o chefe some. `Chefe` (só leitura) dá o objeto do chefe à câmera (ver "Câmera"). Sem *Chefe*, registra um erro e se desliga. A cena `Arena` não tem o componente.
- `CristalColetavel` só coleta se o `ColetorDoJogador` estiver ligado (`isActiveAndEnabled`): é assim que a coleta para fora das ondas.
- Quem precisa saber se o jogo está correndo usa `CicloDaPartida.EmJogo`: `ControladorDoNivel.EmJogo` (carrinhos e faxineiros), `EscolhaDeEvolucao`, `AvisosDeItens` e `PausaDaPartida`. O reaparecimento dos faxineiros usa `EmOnda`, porque o relógio dele só anda nas ondas.

**Decisões técnicas:**
- O jogador é travado desligando os componentes dele, sem cada sistema precisar saber da partida. Os efeitos temporários param junto porque perdem tempo no `MovimentoDoJogador`.
- Recomeçar recarrega a cena: tudo volta ao estado inicial (itens, habilidades, bônus e contagem) sem código de limpeza.
- A luta é uma fase própria (`LutaComChefe`), e não uma onda com o tempo parado, para o fim do tempo, a HUD, a câmera e a apresentação do chefe saberem a diferença. Os sistemas que funcionam nela olham para `EmJogo`.
- A primeira onda usa os itens colocados na cena; as seguintes sorteiam posições com `System.Random` sem semente fixa, então cada partida é diferente.

**Como foi montado na Editor:**
1. **Valores:** pasta `Assets/Dados/Partida`, *Create > Coletor de Cristais > Definição de Partida*, um asset para cada cena (`PartidaDoMercadinho` e `Partida`). Preencha *Prefab De Experiencia*, *Comidas Por Onda* e *Itens De Habilidade* com os prefabs listados acima. Só no `PartidaDoMercadinho`, preencha também *Item Com Ima Liberado* com `Comida_Cafe`.
2. **Cena:** um GameObject vazio `Partida` na raiz, com `Controlador Da Partida` (*Definicao* `PartidaDoMercadinho` no Mercadinho e `Partida` na Arena, *Jogador* o objeto `Jogador`, *Grupo De Itens* o objeto `Cristais`) e `Hud Da Partida`. No Mercadinho, também `Apresentacao Do Chefe`, com *Chefe* a instância `ChefeTutorial` do prefab `ChefeTutorial`.

**Visual do chefe do Mercadinho:** o prefab `Assets/Prefabs/VisualChefeTutorial.prefab` tem a raiz vazia, com o pivô na base, e o filho `Modelo`, o FBX `Meat.fbx`. O `Modelo` tem escala 0,911 (3 m de altura), está centralizado na horizontal, com a base em y = 0, e a frente (o peito) no +Z, como o Carniça. O `Animator` usa o controlador `Assets/Animacoes/ChefeTutorial` e começa no estado `Parado` (`idle_2`, 6 s); com o bool `Andando`, passa ao estado `Andando` (`walk`, 4 s) e volta, em 0,1 s, sem esperar o fim da animação. As animações do FBX estão em loop. Na cena `Mercadinho`, a instância `ChefeTutorial` (do prefab `ChefeTutorial`, a variante com o `ChefeDaArena`; raiz da cena, guardada desligada) fica em (-0,53; 0; 0,6), no fim do corredor central, girada 180° para olhar para a câmera, e é o *Chefe* do `ApresentacaoDoChefe`. O FBX traz também uma cópia mais curta de cada animação (`Meat_Armature.001`), que não é usada. Os materiais do FBX foram remapeados (aba *Materials* do *Model Importer*) para `Chefe_Carne1` e `Chefe_Carne2` (URP Lit, *Base Map* com a textura de cor e a tinta da carne, *Smoothness* 0,2; ver "Tema e paleta").

## Experiência e evolução
**Como funciona no jogo:** vale só no Mercadinho. A Arena não tem barra nem ofertas, mas os efeitos dos itens do chão valem lá.

![A tela de ofertas no Mercadinho: três cartazes de mercado amarelos e vermelhos, com preços em reais (Coxa, Sorvete e Bacon), o da esquerda selecionado e a barra de experiência em 3/9](docs/atualizacoes/ofertas-em-reais.png)

- **Pontos:** cada cristal de experiência **coletado** dá **1 ponto**. Carne crua, coxa, peixe, café, rosquinha e os produtos derrubados (lata, refrigerante, garrafa, biscoito, pão, tomate e picolé) dão **2 pontos** cada. O **membro do chefe** da arena dá **4 pontos**. Só derrubar não basta. A **carne estragada** não dá pontos.
- **Antes do café:** a carne do ponto de partida já deixa a barra em 2/3, e dá para subir de nível sem o Bote. As ofertas que melhoram o Bote podem ser escolhidas antes e passam a valer quando ele é liberado. Até lá, apertar o botão não faz nada, mesmo com um Refrigerante.
- **Níveis:** o Carniça começa no nível 1. As metas são totais acumulados: **3, 9, 27, 81...** (cada uma é 3 vezes a anterior). A barra vai de 3/3 para 3/9, de 9/9 para 9/27 e assim por diante, então cada nível novo começa com 1/3 dela cheio. Os pontos que passam da meta continuam valendo, e mais de um nível de uma vez gera escolhas em fila.
- **Ofertas:** a cada nível, o jogo para e mostra **3 ofertas diferentes**, sorteadas com a mesma chance. É preciso escolher 1: não dá para pular nem trocar. Os itens podem repetir em outras escolhas e acumulam, com estas exceções:
  - a Rosquinha só aparece com o Faro bloqueado, e o Queijo, só com ele liberado;
  - a Pimenta não aparece quando a recarga do Bote já está no mínimo. O Peixe continua aparecendo, porque também aumenta a velocidade.
- **Efeito:** vale na hora. A escolha não conta como coleta, não dá pontos e não muda a "Comida" da HUD.
- **Pausa:** o cronômetro, os carrinhos, as quedas, as recargas, os bônus temporários e o próprio Bote param. Depois, tudo continua de onde parou, até um Bote em andamento.
- **Controles:** clique no cartaz, teclas 1, 2 e 3, setas/WASD e Enter, ou direcional/analógico e botão Sul. Nos primeiros **0,4 s** (tempo real), a tela ignora os comandos. Confirmar não dispara um Bote.
- **Duração:** o progresso vale por uma partida e passa de uma onda para outra. Recomeçar volta ao nível 1 e a 0/3. Nada fica salvo.

| Item | Preço no cartaz | Efeito | Assets de efeito |
|---|---|---|---|
| Carne crua | 6,66 KG | Tamanho +1/6 | `EfeitoTamanho` |
| Coxa | 5,30 PAR | Velocidade +30% por 5 s e depois +0,3 m/s para sempre | `VelocidadeCoxa` |
| Pimenta | 0,50 UN | Recarga do Bote -0,5 s (mínimo de 0,5 s) e os mesmos segundos na da barreira | `RecargaPimenta` |
| Chocolate | 10,10 BARRA | Distância do Bote +10% do valor base | `DuracaoChocolate` |
| Rosquinha | 0,00 UN | Libera o Faro | `LiberarIma` |
| Queijo | 1,50 FATIA | Alcance do Faro +0,5 m para comidas e produtos | `AlcanceQueijo` |
| Pão | 1,80 UN | Tamanho +1/8 | `EfeitoTamanhoPao` |
| Café | 1,24 DOSE | Libera o Bote, se preciso, e dá 1 ricochete; cada café a mais dobra os ricochetes | `LiberarInvestida` e `RicocheteCafe` |
| Bacon | 3,20 FATIA | Tamanho +1/3 e velocidade -20%, multiplicando (dois deixam 64%) | `EfeitoTamanhoBacon` e `VelocidadeBacon` |
| Peixe | 0,25 KG | Velocidade +0,2 m/s, recarga do Bote -0,25 s e os mesmos segundos na da barreira | `VelocidadePeixe` e `RecargaPeixe` |
| Sorvete | 20,00 BOLA | Barreira de gelo: +1 bloqueio (ver "Corpo e tamanho") | `BarreiraSorvete` |
| Refrigerante | 0,99 LATA | Permite carregar o Bote, e cada um aumenta a carga máxima (ver "Investida") | `CargaRefrigerante` |

Só o efeito temporário da Coxa acaba antes do fim da partida. Os preços são em reais, mas de brincadeira: não há dinheiro no jogo. Pão, Café, Peixe e Refrigerante usam os mesmos efeitos na oferta e no chão, assim como a Carne, a Coxa e a Rosquinha. Pimenta, Chocolate, Queijo, Bacon e Sorvete só existem nas ofertas.

**Tela de ofertas:**
- **Título:** "Nível N! Escolha sua oferta", numa faixa escura de lado a lado, para não se misturar com a HUD.
- **Cartaz:** desenho original, feito com formas criadas no código. Tem uma faixa vermelha com ponta ("OFERTA"), o nome, a imagem, o preço bem grande (com "R$" menor no alto, à esquerda, e a unidade embaixo, à direita), o efeito, uma observação e a tecla, como "(1)" (a fonte não tem colchetes).
- **Seleção:** o cartaz selecionado fica 6% maior, inclinado 2° e com borda branca. Os outros ficam mais escuros, então a seleção não depende só da cor.
- **Tamanho:** a fileira fica entre o título e o nível da HUD, com cerca de 92% do tamanho em 16:9, 16:10 e 4:3. Os textos podem quebrar linha ou diminuir até 24 unidades (cerca de 22 com a escala).

**Código** (`Assets/Scripts/Evolucao/` e `Assets/Scripts/Interface/`):
- `ParametrosDeExperiencia` (struct): primeira meta (pelo menos 1) e fator (pelo menos 2), validados no construtor (`ArgumentException`).
- `ProgressoDeExperiencia`: `Nivel`, `Pontos`, `Meta`, `Preenchimento` (pontos ÷ meta), `EscolhasPendentes` e `NivelDaEscolha`. `Ganhar(pontos)` pode subir vários níveis de uma vez, e `ConcluirEscolha()` desconta uma escolha. Um limite evita que as metas passem do maior número inteiro.
- `SorteioDeOpcoes` (estático): `Sortear(disponiveis, quantidade, sorteio)` devolve índices diferentes, com a mesma chance.
- `PausaDoJogo`: `Pausar()` guarda o `Time.timeScale` e o põe em 0; `Retomar()` devolve o valor guardado. Ao entrar no Play Mode, ele volta a 1, mesmo sem recarregar o domínio.
- `OpcaoDeEvolucao` (ScriptableObject, menu *Create > Coletor de Cristais > Evolução > Opção*): o cartaz de um item, com os textos, a imagem e os efeitos. Ele só vira oferta se estiver na lista da `DefinicaoEvolucao`, tiver algum efeito e todos puderem ser oferecidos (`PodeSerOferecida(coletor)`). `Dica` é o texto do cartaz lateral, e só os itens do chão precisam dela. Um cartaz **só de aviso** fica sem efeitos e fora da lista (ver "Avisos de itens e pausa").
- `DefinicaoEvolucao` (ScriptableObject, menu *Create > Coletor de Cristais > Evolução > Definição*): *Primeira Meta* 3, *Fator* 3, *Opcoes Por Escolha* 3 e a lista de *Opcoes*. `Disponiveis(coletor)` filtra as ofertas que podem aparecer.
- `ExperienciaDoJogador` (`MonoBehaviour`, no `Jogador`): guarda o `Progresso` e recebe os pontos da coleta.
- `EscolhaDeEvolucao` (`MonoBehaviour`, no objeto `Partida`, ordem de execução -20): abre as escolhas pendentes (nunca com a pausa do jogador aberta), pausa o jogo, bloqueia a entrada da investida e aplica a oferta escolhida. Depois dos efeitos, o evento `OfertaAplicada` avisa qual foi; um erro em quem escuta vai para o Console. `Ocupada` é verdadeira com uma escolha aberta ou pendente e até o quadro seguinte ao fechamento. Sem opções, ou com um erro ao abrir a tela, descarta a escolha e registra isso no Console: o jogo nunca fica parado sem painel. `TrocarOpcoes(opcoes)` mostra ofertas escolhidas por código (para testes pela CLI, com uma escolha aberta).
- `ElementosDeInterface` e `SistemaDeEventos` (estáticos): o que as telas de ofertas e de pausa têm em comum. O primeiro cria o Canvas de uGUI em *Screen Space - Camera*, o fundo escuro e o título. O segundo cria um `EventSystem` com o mapa `UI`, se a cena não tiver um.
- `PainelDeEscolha`: a tela de ofertas, acima da HUD. Cuida da seleção, das teclas numéricas e da espera de 0,4 s. `Selecionar(indice)` e `Confirmar(indice)` são públicos para testes pela CLI.
- `CartazDeOferta` (um cartaz), com três modos (`ModoDoCartaz`): `Oferta` (efeito, observação e tecla, e pode ser escolhido), `Detalhes` (efeito e observação, na tela de pausa) e `Aviso` (dica e lembrete, no cartaz lateral). Os dois últimos são só de leitura e vêm de `CriarParaLeitura(pai, fonte, modo)`. O `Aviso` tem organização e tamanho próprios. `FaixaDoCartaz` (`MaskableGraphic` que desenha a faixa com ponta, sem imagem) e `MedidasDosCartazes` (C# pura, com as medidas, a escala e a espera).
- `GeradorDeIcones` (só da Editor): `Gerar(modelo, nome, inclinacao, giro)` cria a imagem de um modelo ou prefab em `Assets/Icones/`, com mipmaps, para ela não ficar serrilhada quando aparece pequena. Confira cada imagem: a primeira foto de um material que a Editor ainda não desenhou pode sair apagada e meio transparente. Se isso acontecer, gere de novo. Usa uma cena separada, então a cena aberta não muda. A transparência é calculada a partir de duas fotos, uma com fundo preto e outra com fundo branco.

**Decisões técnicas:**
- A pausa não desliga os componentes do jogador, porque isso cancelaria um Bote em andamento. O botão do Bote fica bloqueado durante a escolha e só volta no quadro seguinte ao fechamento.
- No quadro em que a pausa começa, ainda passa tempo. Por isso, o `ControladorDaPartida` também verifica se há uma escolha pendente antes de avançar o tempo ou encerrar a onda.
- A escolha pendente é descontada antes de o efeito ser aplicado. Assim, um erro num efeito não repete a escolha nem deixa o jogo parado. A velocidade do jogo também volta se o componente for desligado ou destruído.
- A fonte é usada como **dinâmica**, no `Text` do uGUI, sem negrito artificial, conversão, redução nem mudança no arquivo. As sombras são efeitos da interface. Sem a fonte, a tela usa a da HUD e registra um aviso.
- A fonte não tem `[`, `]`, `−`, travessões, `×`, `ª`, `º` nem `•`, e a Unity usaria outra fonte no lugar, sem avisar. Como o `Font.HasCharacter` não serviu para essa conferência, os testes leem os caracteres direto do arquivo (tabela `cmap`) e conferem os textos das telas e dos cartazes. O "C" e o "4" têm um desenho diferente na própria fonte: o "C" pode parecer um "D", como em "Esc" e "Coxa".

**Como criar uma oferta:**
1. Crie ou escolha os assets de efeito em `Assets/Dados/Cristais/Efeitos/`.
2. Gere a imagem, fora do Play Mode: `ColetorDeCristais.Ferramentas.GeradorDeIcones.Gerar("Assets/Terceiros/Kenney/FoodKit/<modelo>.fbx", "<Nome>", 35f, 30f)`. Ajuste os dois ângulos até o item ficar fácil de reconhecer.
3. Em `Assets/Dados/Evolucao`, crie uma `OpcaoDeEvolucao` pelo menu *Create > Coletor de Cristais > Evolução > Opção* e preencha os textos, a imagem e os efeitos. No preço, escreva só o número (ex.: `6,66`): o cartaz já mostra o "R$". Use o hífen (`-`) nos valores negativos.
4. Adicione a opção à lista do asset `Evolucao`, atualize a tabela acima e a lista esperada em `ItensDaEvolucaoTestes`, e rode os testes. Eles conferem os caracteres e se os textos cabem no cartaz. Se o item também existir no chão, siga "Como adicionar um item com cartaz" (em "Avisos de itens e pausa").

**Como foi montado na Editor:** no Mercadinho, o `Jogador` tem `Experiencia Do Jogador` (*Definicao* `Evolucao`) e `Barreira Do Jogador` (*Definicao* `Barreira`), e a `Partida` tem `Escolha De Evolucao` (*Fonte* `Oferta-do-Dia`). O `MontadorDoMercadinho` adiciona e configura esses componentes a cada montagem.

## Avisos de itens e pausa
**Como funciona no jogo:** vale só no Mercadinho. A Arena não tem cartaz lateral nem pausa.

![O começo da partida: o cartaz lateral da Carne crua no canto direito, com uma dica e o lembrete da pausa, encostado na dupla de cartazes do lado da porta do banheiro](docs/atualizacoes/inicio-piso-novo.png)

**Cartaz lateral:** na **primeira coleta** de cada item na partida, o cartaz dele entra deslizando da direita, sem parar o jogo. Ele mostra o nome, a imagem, o preço, uma **dica** do efeito e o lembrete "Esc ou Start: detalhes".
- **Tempo:** fica **5 s**. Itens novos em sequência formam uma fila e, com outro esperando, o atual sai depois de **2,5 s**.
- **O que conta:** só a coleta do chão. Escolher uma oferta não mostra o cartaz lateral. Se o item já tiver sido escolhido numa oferta, a primeira coleta dele no chão ainda mostra.
- **Quando some:** durante uma oferta, na pausa e fora de uma onda. O tempo dele para e depois continua de onde parou. Ele não volta depois da vitória ou da derrota.
- **No início:** a carne crua do ponto de partida é coletada logo no começo, então o cartaz dela é o primeiro de toda partida.

**Pausa:** durante uma onda, **Esc** ou **Start** para o jogo e mostra os itens obtidos no chão e nas ofertas. O mesmo botão volta ao jogo.

![A tela de pausa: à esquerda, a grade com 8 itens e as quantidades, com a Coxa (x2) selecionada; à direita, o cartaz da Coxa com o efeito completo](docs/atualizacoes/pausa-com-itens.png)

- **Grade:** a imagem e a quantidade de cada item, na ordem em que foram obtidos. O mesmo item conta junto, seja do chão ou de uma oferta. Cabem 20 (5 × 4), e uma partida tem no máximo 20: os 15 do chão (os três membros do chefe contam como um item) e os 5 que só existem nas ofertas. Sem itens, aparece "Nenhum item ainda".
- **Cartaz:** à direita, o item selecionado, com o efeito completo e a observação. A tela abre no item do cartaz lateral ou, sem ele, no último obtido. Ao voltar ao jogo, esse cartaz lateral sai, porque já foi lido, e o próximo da fila aparece.
- **Controles:** mouse, setas/WASD ou direcional/analógico trocam o item. Se a tela abrir com o mouse parado em cima da grade, ele só troca o item depois de se mexer ou com um clique.
- **O que para:** o mesmo que para nas ofertas, até um Bote em andamento, que depois continua.
- **Quando não abre:** com uma oferta aberta ou pendente e fora de uma onda (na luta com o chefe, ela abre). O Esc ou Start usado para passar do chefe não pausa a onda seguinte.

**Cartazes só de aviso:** os itens do chão que também são ofertas usam o cartaz da oferta (ver a tabela em "Experiência e evolução"). Os outros 8 têm um cartaz próprio, que nunca é oferecido:

| Item | Preço no cartaz | Efeito | Observação | Asset |
|---|---|---|---|---|
| Lata | 2,49 UN | Experiência +2 | Sem outro efeito | `CartazLata` |
| Garrafa | 4,99 UN | Experiência +2 | Sem outro efeito | `CartazGarrafa` |
| Biscoito | 3,33 UN | Experiência +2 | Sem outro efeito | `CartazBiscoito` |
| Tomate | 7,77 KG | Experiência +2 | Sem outro efeito | `CartazTomate` |
| Picolé | 2,00 UN | Experiência +2 | Sem outro efeito | `CartazPicole` |
| Cristal | 1,00 UN | Experiência +1 | O Faro puxa de mais longe | `CartazCristal` |
| Carne estragada | 0,66 KG | Tamanho +1/12 | Permanente. Não dá experiência | `CartazCarneEstragada` |
| Membro do chefe | 13,13 KG | Tamanho +1/3 | Permanente | `CartazMembroDoChefe` |

As dicas ficam no campo *Dica* dos assets. Os cartazes dos itens com outro efeito não mostram os 2 pontos que a coleta deles também dá.

**Tamanho na tela** (em unidades de uma tela de 1080 de altura):
- **Cartaz lateral:** 164 × 282 em qualquer proporção de tela, 40% da largura de um cartaz da tela de ofertas. A dica tem letras de pelo menos 18, em até 4 linhas, e o lembrete, de 15, em uma linha. Um teste confere isso com todas as dicas. O cartaz cobre uma pequena parte do mapa.
- **Tela de pausa:** o conjunto diminui para caber na largura da tela e entre o título e a HUD.

**Código:**
- `HistoricoDeItens` (C# pura, em `Evolucao/`): os itens obtidos, na ordem, com as quantidades. Cada item é identificado pelo cartaz, e por isso o chão e as ofertas contam juntos. `RegistrarColeta(cartaz)` devolve `true` na primeira coleta do chão, e `RegistrarOferta(cartaz)` só soma.
- `FilaDeAvisos` (C# pura, em `Evolucao/`): o cartaz atual, o tempo dele e a fila. `Duracao` (5 s) e `DuracaoComFila` (2,5 s) são constantes. Cada atualização troca no máximo um cartaz.
- `AvisosDeItens` (`MonoBehaviour`, no objeto `Partida`, em `Evolucao/`): escuta `ColetorDoJogador.Coletado` e `EscolhaDeEvolucao.OfertaAplicada`, guarda o `Historico` e a `Fila` e atualiza o cartaz lateral no `LateUpdate`. Ignora itens sem cartaz. Recarregar a cena começa do zero.
- `AvisoDoItem` (em `Interface/`): o cartaz lateral, num Canvas entre a HUD e as telas (ordem 5), sem receber comandos. As medidas ficam em `MedidasDoAviso`. Ele é montado já no tamanho da tela, e não como um cartaz de oferta reduzido pela escala: a faixa, o nome, a imagem e o preço ocupam menos espaço, o que sobra vai para a dica e o lembrete, e as letras pequenas ficam nítidas.
- `PausaDaPartida` (`MonoBehaviour`, no objeto `Partida`, em `Partida/`, exige `ControladorDaPartida` e `AvisosDeItens`): lê *Acao Pausar* (`Player/Pausar`), usa a `PausaDoJogo` e bloqueia o botão do Bote. `Abrir()` (devolve `false` se não puder abrir) e `Fechar()` são públicos para testes pela CLI.
- `PainelDeItens` e `CelulaDeItem` (em `Interface/`): a tela de pausa (ordem 10) e cada item da grade. `MedidasDaPausa` tem as medidas e diz qual é o item vizinho em cada direção. A célula avisa quando o mouse entra (`PonteiroEntrou`) e se move (`PonteiroMoveu`), e o painel decide se o item muda.
- `PonteiroParado` (C# pura, em `Interface/`): diz se o mouse ainda está onde estava quando a tela abriu. `ComecouAMover(posicao)` devolve `true` só no primeiro movimento. Sem mouse na abertura, qualquer evento já vale.

**Decisões técnicas:**
- Como nas ofertas, a pausa não desliga os componentes do jogador, porque isso cancelaria um Bote em andamento. O botão do Bote só volta no quadro seguinte ao fechamento.
- A `PausaDaPartida` roda depois das ofertas (-20) e antes da investida (-10) e da partida (ordem de execução -15). Com uma oferta `Ocupada`, a pausa não abre, e com a pausa aberta, nenhuma oferta abre. Assim, só uma das duas telas muda a velocidade do jogo por vez.
- O botão só abre a pausa se o jogo (onda ou luta, `CicloDaPartida.EmJogo`) já estava em andamento no quadro anterior. É isso que separa o "qualquer tecla" do chefe da pausa.
- No quadro em que a pausa abre, ainda passa tempo. Por isso, o `ControladorDaPartida` também confere se ela está aberta.
- A velocidade do jogo e o botão do Bote também voltam se o componente da pausa for desligado ou destruído, mesmo que a tela já não exista. Ao fechar, a velocidade volta antes de a tela ser escondida. Assim, um erro na tela não deixa o jogo parado.
- A Unity avisa que o mouse entrou numa célula mesmo quando ela aparece embaixo dele, e isso trocaria o item inicial. O `PonteiroParado` compara posições, e não o `delta` do evento, porque a Unity pode indicar movimento com o mouse parado no primeiro evento depois de criar o `EventSystem`.

**Como adicionar um item com cartaz:**
1. Crie a `DefinicaoCristal` e a variante do prefab (ver "Cristais coletáveis").
2. Se o item já for uma oferta, use o cartaz dela e preencha a *Dica*. Se não for, gere a imagem com o `GeradorDeIcones`, crie uma `OpcaoDeEvolucao` em `Assets/Dados/Evolucao` (`Cartaz<Nome>`) com os textos e a *Dica*, **sem efeitos**, e não a coloque na lista do asset `Evolucao`.
3. Ligue o cartaz no campo *Cartaz* da definição. Cada item do chão precisa de um cartaz só dele.
4. Se for um cartaz só de aviso, atualize a tabela acima. Atualize também os itens esperados em `CartazesDosItensTestes` e rode os testes. Eles conferem os cartazes, as dicas, as imagens, os caracteres da fonte, se os textos cabem e se todos os itens cabem na grade.

**Como foi montado na Editor:** no Mercadinho, a `Partida` tem `Avisos De Itens` (*Fonte* `Oferta-do-Dia`) e `Pausa Da Partida` (*Acao Pausar* `Player/Pausar` e *Fonte* `Oferta-do-Dia`). O `MontadorDoMercadinho` adiciona e configura os dois a cada montagem.

## HUD
**Como funciona no jogo:** a HUD fica por cima da arena, desenhada pela câmera do jogo:
- **Topo, no centro:** a onda e o tempo que falta (ex.: "Onda 1/3   1:42"). No Mercadinho, o texto começa a 8 pixels do topo, e na Arena, a 60. Os pixels são de referência, de uma tela com 1080 de altura.
- **Canto superior esquerdo, só com o fim antecipado ligado:** "Comida: N", quantos itens ainda faltam para ele. Conta os mesmos itens da regra do fim antecipado (ver "Partida, ondas e chefes"). As duas cenas têm o fim antecipado desligado, então o contador não aparece.
- **Canto inferior esquerdo:** um ícone por habilidade, o **Bote**, a investida (vermelho-carne, símbolo "»"), e o **Faro**, o ímã (verde-gosma, símbolo "U"), cada um com o nome embaixo. As cores são as da paleta do tema, nos campos *Cor Da Investida* e *Cor Do Ima* do `HudDaPartida`. Antes de a habilidade ser obtida, o ícone fica cinza e apagado. Obtida, fica colorido. Depois de usar a investida, o ícone dela escurece e vai **enchendo de baixo para cima** durante a recarga (5 s); cheio, a investida está pronta. O ímã não tem recarga e fica aceso depois da rosquinha. O anel no chão continua mostrando quando a investida está pronta.
- **Embaixo, no centro, só com experiência:** o nível (ex.: "Nível 2") e uma barra verde-gosma com os pontos e a meta (ex.: "3/9"). O preenchimento é pontos ÷ meta. Na Arena, ela não aparece.
- **Centro:** a mensagem de cada fase (chefe, vitória, derrota), como antes. Na luta com o chefe, não há mensagem, e o cronômetro fica em 0:00.

O tamanho do Carniça não aparece na HUD.

**Código** (`Assets/Scripts/Interface/`, namespace `ColetorDeCristais.Interface`):
- `IndicadorDeHabilidade` (struct, C# pura): `Calcular(obtida, recargaRestante, recargaTotal)` devolve o `Estado` (`EstadoDaHabilidade`: `Bloqueada`, `EmRecarga` ou `Pronta`) e o `Preenchimento` de 0 a 1 (na recarga, a parte já recarregada). Sem recarga (total zero), uma habilidade obtida está sempre pronta. Valores inválidos contam como zero.
- `HudDaPartida` (`MonoBehaviour`, no objeto `Partida` das duas cenas, exige `ControladorDaPartida`): cria no `Awake` um Canvas de uGUI em *Screen Space - Camera* na câmera principal (referência 1920×1080, escala pela altura), com os textos (`Text` com a fonte embutida `LegacyRuntime.ttf` e sombra preta) e os ícones (`Image`s sem sprite: fundo escuro, quadrado colorido e um véu escuro cuja borda de baixo sobe com o `Preenchimento`). No `LateUpdate`, lê o `ControladorDaPartida` (`Ciclo`, `AguardandoTecla` e `ItensQueFaltam`) e, do *Jogador* dele, o `InvestidaDoJogador` (`Investida.Liberada`, `RecargaRestante` e `RecargaTotal`) e o `ImaDoJogador` (`Ima.Liberada`). Os textos só são refeitos quando o valor muda. `TextoDaMensagem(estado, onda, aguardandoTecla)`, `TextoDosItens(itensQueFaltam)`, `TextoDoNivel(nivel)` e `TextoDosPontos(pontos, meta)` (estáticos, testados) montam os textos. A barra de experiência só é criada se o *Jogador* tiver `ExperienciaDoJogador` (*Tamanho Da Barra* 560 × 40 e *Cor Da Experiencia* `Gosma`). Campos: *Tamanho Do Cronometro* 48, *Distancia Do Cronometro Ao Topo* (padrão 60, a `PadraoDaDistanciaDoCronometroAoTopo`; 8 no Mercadinho), *Tamanho Da Mensagem* 64, *Tamanho Dos Itens* 48, *Tamanho Do Icone* 120, *Cor Da Investida* ciano (0,2; 0,9; 1) e *Cor Do Ima* rosa (1; 0,55; 0,75). Sem jogador ou sem o componente de uma habilidade, o ícone dela não aparece.

**Decisões técnicas:**
- uGUI, como a interface que já existia: a HUD é criada pelo código no `Awake`, sem prefab nem asset de UI, e os textos usam o `Text` legado com a fonte embutida (o projeto não tem os recursos do TextMeshPro importados). Os ícones são formas e letras simples até haver arte.
- O `HudDaPartida.cs.meta` tem o GUID que as cenas já usavam para a interface da partida: as duas cenas apontam para ele sem configuração extra.
- O contador usa a mesma regra do fim antecipado (`RegraDoFimAntecipado.ItensQueFaltam`), medida pelo `ControladorDaPartida` uma vez por quadro, então o número e o fim da onda nunca discordam.

## Mercadinho
**Como funciona no jogo:** o Mercadinho é a cena principal do jogo, `Assets/Scenes/Mercadinho.unity`, a primeira do Build Profile. É um mercado em escala de supermercado real (gôndolas de cerca de 1 m e corredores de 2,1 m).

![O Carniça ao sul da ilha de 4 geladeiras. Ao norte dela, as 2 geladeiras da parede, uma dupla de cartazes e as portas do banheiro e da limpeza](docs/atualizacoes/ilha-de-geladeiras.png)

![O Carniça no banheiro, com dois vasos, uma pia com espelho e uma lixeira. À direita, a limpeza, com a lavadora, a secadora e a estante, e, à esquerda, o fundo](docs/atualizacoes/salas-novas.png)

![O Carniça no fundo, com cinco cartazes tortos na parede norte. Embaixo, à esquerda, o café na área dos funcionários](docs/atualizacoes/fundo-aberto.png)

- **Partida:** 3 ondas de 150 s, com o asset `PartidaDoMercadinho`, só desta cena (ver "Partida, ondas e chefes"). A onda acaba quando o tempo acaba, mesmo durante um Bote. Coletar tudo não a encerra.
- **Chefe:** no fim da onda 1, o chefe faxineiro entra fora da tela e luta (ver "Faxineiro"). No fim das ondas 2 e 3, o visual do chefe (o Meat Monstrosity, parado) aparece no fim do corredor central e some quando a próxima onda começa.
- **Planta** (salão com 22 m de largura, x de -11 a 11), de sul a norte:
  - **frente** com os cantos chanfrados: as paredes leste e oeste vão até z = -11, e a frente desce em diagonal até a **entrada** (7 m, de x = -3,5 a 3,5, em z = -13), fechada por uma parede com porta. Junto das paredes chanfradas, o piso de madeira vai até a parede, sem buracos;
  - **hortifrúti** na parede oeste, uma fileira de 5 bancadas de verduras (1,2 × 6,32 m, x de -11 a -9,8, z de -11,32 a -5), das geladeiras até a parede diagonal da frente;
  - **duas gôndolas à esquerda** (z de -9,32 a -4,2), olhando para leste, e **três à direita** (z de -5,76 a -0,64), olhando para oeste, cada uma com 4 peças de prateleira (1,12 × 5,12 m);
  - **três caixas** (1,44 × 1,36 m, z de -9,83 a -8,47), um ao sul de cada gôndola da direita; em frente (ao sul) de cada caixa, a 0,1 m dele e dentro da largura dele, uma **máquina de chiclete** (a oeste) e um **display pequeno** (a leste);
  - **bebidas** numa ponta de gôndola (1,12 × 0,56 m) na ponta sul de cada uma das 5 gôndolas;
  - na frente, duas **bancadas de pães** (1,12 × 0,96 m, centros em (-5,84; -11,88) e (-4,76; -12,17)) à esquerda da entrada, giradas 14,93°: de costas para a parede diagonal, encostadas nela e uma na outra, e viradas para o salão;
  - **prateleira de bebidas** na parede leste (0,64 × 5,12 m, z de -5,76 a -0,64), ao lado da última gôndola da direita e virada para o corredor;
  - **geladeiras** (1,6 × 0,77 m cada): 4 na parede oeste do salão, entre o hortifrúti e a parede da porta fechada (z de -5 a 1,4);
  - **ilha de geladeiras:** 4, ao norte das gôndolas da direita (x de 2,1 a 8,9, z de 1,41 a 2,18), viradas para o sul. Dá para andar em volta dela: ficam 4,1 m até as Ofertas, 2,1 m até a parede leste e 2,05 m até as gôndolas, ao sul, e até as 2 geladeiras da parede, ao norte. Vista pela câmera, ela cobre parte do piso logo ao norte;
  - **ilha de Ofertas:** dois balcões de 6 × 1 m (x de -8 a -2), em z de 1 a 2 e de -2,1 a -1,1, com o **início** entre eles, em (-5; -0,05);
  - **norte do salão:** piso livre (z de 2 a 5, x de -8 a 11, menos os 0,18 m do norte da ilha de geladeiras), que liga a ilha, as entradas do fundo e as portas das salas. Outras 2 **geladeiras** ficam encostadas na parede a leste da entrada do meio (x de 0,8 a 4, z de 4,23 a 5), a 2,05 m da ilha;
  - **área dos funcionários** (x de -11 a -8, z de 2,6 a 5): aberta a leste para o salão (2,4 m) e ao norte para o fundo (3 m). A parede ao sul dela (z de 2 a 2,6) tem uma **porta fechada**. Na parede oeste ficam um armário com cafeteira, um cabideiro e duas caixas empilhadas;
  - **fundo** (açougue e frios): de x = -11 até a parede leste do fundo, em x = 4, e de z = 5 até a parede norte, em z = 9. Tem **duas entradas**: pelo meio, com 2,4 m (x de -1,6 a 0,8), em frente ao corredor central, e pela área dos funcionários;
  - no fundo, 5 **geladeiras** na parede norte (x de -4,6 a 3,4) e **balcões de freezers** (0,8 × 0,6 m cada): 4 na parede leste (z de 5,6 a 9) e, atrás das paredes ao sul (z de 5,6 a 6,2), 8 a oeste da entrada do meio (x de -8 a -1,6) e 3 a leste (x de 0,8 a 3,4);
  - **banheiro** (x de 4,6 a 7,5) e **limpeza** (x de 8,1 a 11), os dois em z de 5,6 a 9 (2,9 × 3,4 m). Cada um tem uma porta de 2,1 m, sempre aberta: x de 5,4 a 7,5 no banheiro e de 8,1 a 10,2 na limpeza. Na parede norte do banheiro ficam 2 vasos, uma pia com espelho e uma lixeira. Na da limpeza, uma lavadora, uma secadora com uma caixa em cima, uma estante e um carrinho de carga, quase todo escondido pela estante;
  - **paredes internas**, com 1 m de altura e 0,6 m de espessura: em z de 5 a 5,6, a oeste da entrada do meio (x de -8 a -1,6), a leste dela (x de 0,8 a 4), a oeste da porta do banheiro (x de 4 a 5,4) e a leste da porta da limpeza (x de 10,2 a 11); a parede leste do fundo (x de 4 a 4,6); e a divisória entre as salas (x de 7,5 a 8,1, z de 5 a 9). As pontas livres e o encontro com a parede leste do fundo têm colunas, que ficam dentro do comprimento das paredes.
- **Móveis:** têm colisão, mas não derrubam itens. O espelho não tem colisão própria. Ele fica na parede, atrás da pia, e vai até o topo dela. A parte de baixo fica escondida pela pia. Nenhum móvel ocupa mais de 0,9 m a partir da parede, e na frente deles ficam pelo menos 2,1 m livres.
- **Corredores:** 2,1 m entre as peças e entre a última gôndola e a prateleira da parede leste. O corredor do hortifrúti tem 1,6 m a mais (3,7 m, de x = -9,8 a -6,1). O corredor central, entre as gôndolas da esquerda e as da direita, fica com o que sobra (2,46 m com corredores de 2,1 m). Entre o topo das gôndolas da direita e a ilha de geladeiras, a passagem tem 2,05 m, e entre as bebidas delas e os caixas, 2,15 m. No fundo, entre os freezers e as geladeiras, ela tem 2,03 m.
- **Tamanho e passagens:** um Carniça grande demais não passa por todos os lugares. Nos testes, andando:

  | Caminho | Completou nos tamanhos testados | Acima disso |
  |---|---|---|
  | Em volta da ilha de geladeiras, nos dois sentidos | Até 2,042 | De 2,083 a 2,167, não completou a volta |
  | Passar ao norte da ilha, até perto das portas do banheiro e da limpeza, e voltar | Até 2,042 | De 2,083 a 2,417, não passou |
  | Chegar perto das mesmas portas pelos caixas e pelo último corredor da direita, e voltar | Até 2,083 | De 2,125 a 2,208, não chegou |
  | Passar entre as bebidas e os caixas, ida e volta | Até 2,125 | De 2,167 a 2,417, não passou |
  | Cada um dos três corredores da direita, ida e volta | Até 2,083 | De 2,125 a 2,417, não passou |
  | Volta pelas duas entradas do fundo, nos dois sentidos | Até 2 | Em 2,1, parou entre os freezers e as geladeiras |
  | Entrar no banheiro e sair | Até 2,095 | Em 2,099, entrou em 1 de 5 tentativas e precisou de um pequeno desvio para sair. **Em 2,1, na medida da porta, o resultado variou:** num teste, entrou e não conseguiu sair; em outro, não entrou. De 2,101 a 2,417, não entrou |
  | Entrar na limpeza e sair | Até 2,095 | Em 2,099, entrou em 1 de 5 tentativas e precisou de um pequeno desvio para sair. De 2,1 a 2,417, não entrou |
  | Entrar no fundo pelo meio e sair | Até 2,1 | De 2,125 a 2,375, entrou, parou antes do ponto final e conseguiu sair. Em 2,4 e 2,417, não entrou |
  | Ir até perto do café e voltar, pelo salão e pelo fundo | Até 2,208 | Em 2,25, só chegou pelo salão. De 2,292 a 2,417, parou antes do ponto final. Sempre conseguiu voltar |

  Com os efeitos atuais, todo tamanho é um múltiplo de 1/24. Os mais próximos da largura das portas do banheiro e da limpeza são 2,083, que entra e sai, e 2,125, que não entra. Por isso, ninguém fica preso nessas salas só andando. **Quem cresce lá dentro até 2,125 ou mais não consegue sair**, nem com o Bote, até diminuir. Como os itens novos das ondas 2 e 3 também aparecem nas salas, uma carne coletada lá dentro a partir de 1,958 (47/24) ou um pão a partir de 2 (48/24) já prendem o Carniça.

  Em 2,083, o Carniça não passa ao sul nem ao norte da ilha. Ele ainda chega às duas salas e volta pela passagem dos caixas, pelo último corredor da direita e a leste da ilha. Nesse caminho, o Carniça quase enche a largura do corredor, que também tem um carrinho. Os testes foram feitos sem ele.

  **Crescer em outros lugares estreitos também pode prender o Carniça até ele diminuir.** Nos testes, nem andando nem com Botes ele saiu destes lugares:
  - perto das portas das salas, entre a ilha e a parede leste ou num corredor da direita: a partir de **2,125**;
  - ao sul da ilha: a partir de **2,125**, menos em frente à primeira gôndola da direita, de onde sempre saiu. Em frente à segunda, em 2,083, ele só saiu depois de Botes;
  - entre as bebidas e os caixas: a partir de **2,167**.

- **Carrinhos:** um por corredor (6), em vai e vem a 2 m/s, em momentos diferentes do ciclo: nos dois corredores da esquerda, de z = -9,6 a -2,93; no central, de -10,5 a -0,53; nos três da direita, de -9,6 a -1,77. No corredor do hortifrúti, o carrinho anda no meio (x = -7,95), com 1,5 m livre de cada lado. Quem fica na frente de um carrinho é empurrado e leva uma **batida**: encolhe 1/6, é jogado 3 m para a frente do carrinho e fica 1 s sem levar outra (ver "Corpo e tamanho"). Quem continua na frente depois disso leva outra batida. Se o Carniça não tiver para onde ir (ex.: entre o carrinho e as Ofertas), o carrinho dá a batida e **volta na hora**, sem girar, mesmo se parar a poucos centímetros dele. Ele vai até a outra ponta e segue o vai e vem normal. Por isso, os momentos do ciclo podem mudar durante a partida. Encostar de lado não faz nada. Uma investida que ricocheteia no carrinho não leva a batida, e a barreira de gelo bloqueia batidas e deixa lentos os carrinhos próximos (ver "Investida" e "Corpo e tamanho"). Fora da onda, os carrinhos param. Os faxineiros também são empurrados, sem dano (ver "Faxineiro").
- **Segredo das peças:** uma investida contra uma peça derruba um item, **uma vez por peça em toda a partida** (não volta na onda seguinte). Andando, nada cai. São 78 peças:

  | Peças | Quantas | O que cai |
  |---|---|---|
  | Gôndolas | 20 | Lata, refrigerante, garrafa ou biscoito |
  | Bancadas de verduras | 5 | Tomate |
  | Pilhas de latas das Ofertas | 12 | Lata |
  | Bebidas: 5 pontas de gôndola e 4 na parede leste | 9 | Refrigerante ou garrafa |
  | Bancadas de pães | 2 | Pão |
  | Freezers do açougue | 15 | Picolé |
  | Geladeiras: 10 no salão e 5 no açougue | 15 | Refrigerante ou garrafa |

  Os caixas, as máquinas de chiclete e os displays não derrubam nada.

  O produto sai do alto da peça, na frente do personagem, e cai em arco (sobe 0,3 m e desce em 0,4 s) até o chão, a 0,8 m da face batida e 1,5 m para um lado sorteado, longe o bastante para não ser coletado na hora. Durante a queda, ele não pode ser coletado nem puxado pelo ímã. Coletado, ele conta e dá 2 pontos de experiência. O refrigerante também permite carregar o Bote. Todos têm ímã reduzido.
  - A ilha de geladeiras pode derrubar itens pelos quatro lados. As 2 geladeiras a leste da entrada do meio e os freezers, só pelos lados livres: por trás, as paredes impedem que um Bote chegue a eles.
  - Os dois freezers das pontas da parede leste do açougue ficam quase todos atrás das peças vizinhas. Não há posição conhecida de onde um Bote alcance o do canto norte (`Acougue_3_Peca_4`). Nos testes, o do canto sul (`Acougue_3_Peca_1`) foi alcançado até o tamanho 0,4167, mas não a partir de 0,5. Como a carne do início já leva o Carniça a 0,5, ele quase sempre fica fora de alcance. Entre a última geladeira da parede oeste e a parede da porta fechada há um canto de cerca de 0,6 × 0,77 m. De dentro dele, a geladeira não derruba nada; pela frente, derruba.
- **Onde o produto cai:** só num **lugar livre**, isto é, com espaço em volta (0,4 m) e sem nada sólido na linha reta até o personagem. Assim, ele não cai em outra peça nem atrás de uma parede. Se o lugar sorteado não servir, o jogo tenta o outro lado e depois distâncias menores para os lados (1,2 e 0,9 m). Se nenhum servir, **não cai nada e a peça continua disponível**. O personagem e os carrinhos não atrapalham a escolha. Uma investida que desliza ao longo de uma fileira ou ricocheteia pode derrubar um produto de cada peça em que encosta. Com mais ricochetes, ela pode derrubar mais itens e coletar os que estiverem no caminho.
- **Itens:** a carne no início; uma coxa no corredor do hortifrúti e outra na entrada; um peixe no corredor entre as gôndolas da esquerda e outro no primeiro corredor da direita; o **café** na área dos funcionários, em (-9,05; 3,8); 4 cristais de experiência pelo salão; no fundo, a rosquinha e 10 cristais de experiência numa linha de x = -9 a 2, em z = 7. Dá para chegar a todos andando.
- **Itens novos das ondas 2 e 3:** aparecem no salão, na área dos funcionários, no banheiro e na limpeza (x de -10,5 a 10,5 e z de -10,5 a 8,5), a pelo menos 0,5 m das paredes, das peças e dos móveis. Não aparecem no fundo nem nas portas do banheiro e da limpeza. Assim, eles ficam a pelo menos 0,5 m da porta, tanto no salão quanto dentro da sala. Enquanto o café da cena estiver na área dos funcionários, nenhum item novo cabe nela: todo ponto livre dela fica a menos de 1,5 m dele. Em 36 partidas sem coletar nada, cerca de 1 em cada 40 itens novos apareceu no banheiro e outro tanto na limpeza. Em outras 36, com o café já coletado, a área dos funcionários recebeu uma parte parecida. Um item novo pode ficar no caminho de um carrinho, como os que já estão na cena. As quantidades estão em "Partida, ondas e chefes".
- **Escala das peças:** prateleiras, caixas, geladeiras, chiclete, displays dos caixas, pães e a prateleira de bebidas da parede leste ×1,6, bebidas das pontas de gôndola ×1,4 (a largura da gôndola), carrinhos ×2 (0,7 × 1,07 m), verduras ×2, Ofertas ×1,25 e freezers, estante e carrinho de carga ×1. Os modelos do `FurnitureKit` são cerca de 5 vezes maiores que os do `MiniShop`, e por isso usam escalas de 0,13 a 0,2. Com corredores de 2,1 m, sobram 0,7 m de cada lado de um carrinho. O diâmetro da colisão do Carniça é igual ao tamanho dele (1/3 m no começo, 0,5 m depois da carne do início, 1 m com 4 carnes), então ele passa ao lado de um carrinho até o tamanho 0,7; maior que isso, precisa esperar o carrinho voltar ou dar a volta por outro corredor.
- **Visual:** piso de madeira (`floor-wood`) no salão e branco (`floor`) no fundo, nas três áreas, sob as paredes internas e nas passagens entre elas; colunas (`column`) nos cantos das paredes e nas paredes internas.
- **Cartazes nas paredes:** 10 versões simples dos cartazes de oferta, só com a faixa, a imagem e o preço, sem "R$" nem unidade. O tamanho base é de 0,45 × 0,83 m. Ficam em pé, a 8 cm da parede, sem colisão. **Todos são tortos**, com alturas, tamanhos e espaços diferentes, mas ficam sempre nos mesmos lugares:

  | Parede | Cartaz | Meio | Inclinação | Tamanho |
  |---|---|---|---|---|
  | Norte do fundo, à esquerda das geladeiras | Café | x = -10,15 | 12° | 93% |
  | | Rosquinha | x = -9,05 | -5° | 96% |
  | | Dupla: Refrigerante e Pão | x = -7,72 e -7,22 | 9° e -11° | 95% e 92% |
  | | Peixe | x = -5,55 | 6° | 90% |
  | Leste do fundo | Carne crua | z = 7,6 | 4° | cerca de 71% |
  | Nordeste, entre as geladeiras e a porta do banheiro | Dupla: Carne crua e Coxa | x = 4,42 e 4,9 | 8° e -10° | 90% e 88% |
  | A oeste da entrada do meio | Peixe | x = -6,35 | -13° | 92% |
  | | Pão | x = -3,45 | 4° | 100% |

  Na inclinação positiva, o topo vai para a direita de quem olha o cartaz. O ponto mais baixo fica de 13 a 17 cm do chão, menos no da parede leste do fundo, que fica 5 cm acima dos freezers. Nenhum passa do topo da parede. Em cada dupla, só as pontas de cima se encontram, e o segundo cartaz fica 2 cm na frente do primeiro, sem cobrir o preço nem a imagem dele. Quando a câmera está mais a oeste, a geladeira ao lado esconde parte do cartaz da Carne crua da parede nordeste. As outras paredes não têm cartazes.
- **Colisões altas:** as colisões das paredes, das peças sólidas e dos carrinhos têm **6 m de altura**, bem mais que os modelos, para o Carniça não subir nelas (ver as decisões técnicas). Isso não aparece na tela, e os itens continuam saindo do alto de cada peça. O piso não muda.
- **Câmera:** segue o Carniça, com a mesma inclinação da Arena (60°). Os limites são o retângulo que contém o mercado, mais os 0,6 m das paredes: x de -11,6 a 11,6 e z de -13,6 a 9,6. Ver "Câmera".

Os valores ficam no asset `Assets/Dados/Nivel/Mercadinho` e podem ser ajustados no Inspector. Os vãos, as áreas e os limites da câmera são gravados pelo `MontadorDoMercadinho` a cada montagem. Mude essas medidas na planta, não no asset.

**Como montar a cena ou mudar a largura dos corredores:** com a Editor aberta, fora do Play Mode e sem alterações por salvar em outra cena aberta, rode na raiz do projeto:
```powershell
unity command script eval --project-path . --code "ColetorDeCristais.Ferramentas.MontadorDoMercadinho.Montar(2.1f)" --timeout 240
```
O número é a largura dos corredores, de 1,2 m até cerca de 2,35 m (acima disso, o corredor central fica com menos de 1,2 m). A ferramenta abre o Mercadinho, refaz as paredes, o piso, as peças, os móveis, os cartazes das paredes, os carrinhos, os itens, a posição do jogador e do chefe e a câmera (o `CameraDoJogador`, o fundo e a posição do início da partida em 16:9), liga o `PartidaDoMercadinho`, o reaparecimento dos faxineiros e o sangue do chão, sobe o cronômetro da `HudDaPartida` (*Distancia Do Cronometro Ao Topo* 8, a `DistanciaDoCronometroAoTopo` do montador), grava o asset `Assets/Dados/Nivel/Mercadinho` (a lista de vãos, vazia, os limites da câmera, a área e a folga dos itens novos, as áreas sem itens novos e as áreas fora do fim antecipado), gera a malha de navegação do chefe da arena e salva a cena. Se algum valor do asset `Assets/Dados/Camera/Mercadinho` for inválido, ela para com um erro antes de mudar a cena. Se faltar a cena, o asset de nível, a `Partida`, o asset da câmera, o prefab de algum item das listas das peças (verduras, latas, bebidas, pães e picolés), o modelo de algum móvel, a oferta de algum cartaz, a fonte, a ação `Player/Pausar`, o asset `Assets/Dados/Inimigos/ReaparecimentoDosFaxineiros`, o asset `Assets/Dados/Sangue/Sangue` ou o material `Assets/Materiais/SangueNoChao`, ela para antes de mudar a cena, com um aviso ou, no caso desses prefabs, com um erro. **Os outros modelos, prefabs, assets e objetos da cena não são conferidos antes:** se faltar algum, a cena aberta pode ficar incompleta. Ela só é salva no fim. Se a montagem parar com um erro antes disso, recarregue a cena sem salvar. Ajustes feitos à mão nesses objetos se perdem quando a cena é montada de novo.

Com outra largura, o teste `Nivel_IgualAPlanta` falha, porque compara o asset com a planta padrão (2,1 m). Se a nova largura for definitiva, mude também `LarguraDoCorredorPadrao`.

**Objetos que a cena precisa ter:** o montador não cria a cena do zero. Ele usa estes objetos, que já existem nela:
- `Jogador`, com os componentes do personagem e o `Impacto Da Investida`;
- `Partida`, com `Controlador Da Partida` (*Jogador* e *Grupo De Itens* `Cristais`), `Hud Da Partida` e `Apresentacao Do Chefe` (*Chefe* `ChefeTutorial`);
- `Nivel`, com `Controlador Do Nivel` (*Jogador*, *Partida* e *Grupo De Itens* `Cristais`) e `Malha De Navegacao` (*Dados* `NavegacaoDoMercadinho`);
- `Mercado` (o piso e as paredes), `Cristais` (os itens) e `Main Camera`;
- `ChefeTutorial`, a instância do prefab `ChefeTutorial` (com *Nivel* o objeto `Nivel`), guardada desligada.

Os produtos que caem das peças são Prefab Variants de `Cristal` com modelos do Food Kit (ver "Cristais coletáveis").

**Build Profile:** `Mercadinho` primeiro e `Arena` depois. Recomeçar a partida recarrega a cena pela posição dela nessa lista, e um teste confere a ordem e os GUIDs. Ao trocar uma cena por outra com o mesmo caminho, confira o GUID: a Editor pode manter o da cena antiga.

**Código** (`Assets/Scripts/Nivel/`):
- `Retangulo` (struct serializável, C# puro): retângulo no chão alinhado aos eixos (`x` = X do mundo, `y` = Z do mundo), usado nos vãos, nas bases das prateleiras e dos carrinhos e nas áreas sem itens. `PelosCantos`, `Minimo`, `Maximo`, `Contem` (a borda conta), `PontoMaisProximo`, `DistanciaAte`, `ComCentro` e `Valido` (falso com tamanho zero, como um item novo de lista no Inspector).
- `VaiEVem` (estático, C# puro): `Posicao(inicio, fim, velocidade, tempo, fase)` e `Percorrido(...)`. A posição vem direto do tempo acumulado (em `double`), então é a mesma em qualquer taxa de quadros; a `fase` (0 a 1) adianta o ciclo. `TempoDaVolta(distancia, velocidade, tempo, fase)` devolve o tempo em que o objeto está no mesmo lugar, mas no outro sentido, para ele virar sem pular de posição.
- `Empurrao` (estático, C# puro): `Calcular(obstaculo, movimento, personagem, raio, folga)`. Se, com o obstáculo na posição nova, o círculo do personagem ficou sobreposto a ele, devolve o deslocamento na direção do movimento do obstáculo que tira o personagem de lá, mais a folga. A saída do retângulo "engordado" pelo raio (convexo) é achada por busca binária, então funciona também na quina. `SemSaida(antes, depois, personagem, raio, pele, espacoLivre)` diz se quem está na frente ficaria sem espaço se o obstáculo andasse, e `EspacoNecessario(pele)` dá esse espaço: uma pele de cada lado e 0,01 m de folga. Quem está atrás, ao lado ou só raspando no canto não conta. `Limitar(empurrao, espacoLivre, out semSaida)` encurta um empurrão até o espaço livre e diz se faltou espaço (usado no faxineiro, que não atravessa o que está atrás).
- `RegraDeQueda` (estática, C# pura): `Caiu(posicao, emInvestida, vaos)`, `SeguraOFimDaOnda(posicao, emInvestida, vaos)` (num nível com vão, verdadeiro durante a investida ou com o centro do personagem sobre o vão; a posição conta porque, no quadro em que a investida termina, a queda ainda não foi conferida) e `Descida(tempo, gravidade, profundidade)` (queda livre com limite, só o desenho).
- `EstadoDaPrateleira` (C# puro):
  - `PodeDerrubar(emInvestida)` só consulta, e `TentarDerrubar(emInvestida)` usa a peça (só na primeira vez, durante uma investida);
  - `ListaDeProdutos(daPeca, doNivel)` devolve a lista da peça ou, se ela estiver vazia, a do nível, e `SortearProduto` sorteia o índice;
  - `PosicaoDoProduto(peca, giro, personagem, afastamento, deslocamentoLateral)` faz a conta nos eixos da peça (a versão sem `giro` serve para peças alinhadas aos eixos), e `NormalDaFace` diz a face batida;
  - `AlturaDaSaida(baseDaColisao, topoDaColisao, alturaDaPeca)` devolve a altura de onde o produto sai: a da peça, sem passar do topo da colisão, ou o topo, se a altura da peça for zero;
  - `TentarEscolherLugar(..., livre, out lugar)` testa os lugares em ordem (100%, 80% e 60% do deslocamento lateral, sempre primeiro no lado sorteado) com a função `livre` recebida e devolve `false` se nenhum servir.
- `DefinicaoNivel` (ScriptableObject, menu *Create > Coletor de Cristais > Definição de Nível*): *Vaos* (vazio no Mercadinho; só os testes usam um nível com vão), *Gravidade Da Queda* 20, *Profundidade Da Queda* 5, *Area Dos Itens Novos* (no Mercadinho, centro (0; -3), tamanho (21; 15); com tamanho zero, vale o *Limite Da Area* da partida), *Folga Dos Itens Novos* 0,5 (zero por padrão; não muda onde a carne estragada pode cair), *Areas Sem Itens Novos* (no Mercadinho, as peças, os móveis, as paredes internas, a da porta fechada, o fundo e as três áreas), *Limites Da Camera* (no Mercadinho, centro (0; -2), tamanho (23,2; 23,2)), *Velocidade Dos Carrinhos* 2, *Produtos* (lata, refrigerante, garrafa e biscoito, usados pelas peças sem lista própria), *Afastamento Do Produto* 0,8, *Deslocamento Lateral Do Produto* 1,5 e *Altura Do Produto* 0,8, *Duracao Da Queda Do Produto* 0,4 (zero: aparece direto no chão) e *Altura Do Arco Do Produto* 0,3 e *Areas Fora Do Fim Antecipado* (vazio no Mercadinho; só valem com o fim antecipado ligado na partida). `ZonasSemItensNovos` junta os vãos e as áreas.
- `ControladorDoNivel` (`MonoBehaviour`, no objeto `Nivel`): no `LateUpdate`, depois da investida andar no quadro, aplica a `RegraDeQueda` durante a onda; ao cair, chama `ControladorDaPartida.DerrotarJogador()` e afunda o jogador. `EmJogo` diz se a partida está numa onda, e `Partida` dá a partida da cena (usada pelo reaparecimento dos faxineiros). Também guarda o sorteio e as referências que os carrinhos e as prateleiras usam.
- `CarrinhoVaiEVem` (`MonoBehaviour`, em cada carrinho, com `BoxCollider` e `Rigidbody` cinemático): *Ponto De Volta* (o fim do percurso do corredor) e *Fase* (diferente em cada carrinho). A cada quadro em jogo, calcula a posição nova, empurra o jogador com `CharacterController.Move` e só depois anda. Perto do jogador, mede com um `CapsuleCast` o espaço livre depois dele. Se `Empurrao.SemSaida` disser que falta espaço, dá a batida, não anda nesse quadro e usa o `VaiEVem.TempoDaVolta` para voltar do mesmo lugar. O raio usado no empurrão é o do `CharacterController` vezes a escala do personagem (o tamanho). Quando empurra ou vira, também chama `CorpoDoJogador.ReceberBatida` com a direção do movimento do carrinho (o `ControladorDoNivel` expõe o `CorpoDoJogador`). Se a investida em andamento já ricocheteou nele, ou se ricochetear quando ele a alcança, ele empurra ou vira sem bater. Perto da barreira de gelo, o tempo acumulado dele passa mais devagar (`BarreiraDoJogador.FatorDeVelocidade`), então ele fica lento sem pular de posição. Depois do jogador, empurra os faxineiros (`Faxineiro.SerEmpurrado`) achados por um `OverlapBox` em volta da base nova, 0,5 m maior de cada lado (até 16, sem criar lixo na memória). Se algum fica sem espaço, ou se um `ChefeDaArena` vivo está à frente, ele não anda nesse quadro e volta, sem batida.
- `PrateleiraSecreta` (`MonoBehaviour`, em cada peça que derruba produtos, no mesmo objeto do colisor): *Produtos* é a lista da peça; **vazia, vale a do nível** (é o caso das gôndolas). `ReceberBatida(personagem, emInvestida)` sorteia o produto, procura um lugar livre e só então usa a peça: instancia o produto no alto da face batida (dentro de `Cristais`), na altura *Altura Da Peca* (zero: o topo da colisão), e chama `QuedaDoItem.Derrubar` até o lugar. Com `BoxCollider`, a base da peça vem do tamanho, da escala e do giro em Y; com outro colisor, dos limites (`bounds`). Sem produto para derrubar, avisa no Console uma vez.
- `ImpactoDaInvestida` (`MonoBehaviour`, no `Jogador`): escuta o `InvestidaDoJogador.Bateu` e avisa a `PrateleiraSecreta` batida. Esse aviso só vem do deslocamento da investida, inclusive no último quadro do avanço, e não inclui as batidas de um passo descartado.

**Código da planta e do montador** (`Assets/Scripts/Ferramentas/`):
- `PlantaDoMercadinho` (C# pura): calcula a planta a partir da largura dos corredores: `Contorno` (as paredes externas), `LimitesDaCamera` (o retângulo que o contém, mais a `EspessuraDaParede`), `Hortifruti`, `GondolasDaEsquerda`, `GondolasDaDireita`, `BalcoesDeOfertas`, `Caixas`, `BalcoesDoAcougue`, `Geladeiras`, `PontasDasGondolas`, `Chicletes`, `DisplaysDosCaixas`, `BancadasDePaes`, `PrateleiraDaParede`, `Fundo`, `AreaDosFuncionarios`, `Banheiro`, `Limpeza`, `AreasForaDoFimAntecipado` (vazia), `EntradaDoFundo`, `PortaDoBanheiro` e `PortaDaLimpeza` (começo e fim, em x, de cada passagem), `Corredores` (centro em x, largura e percurso do carrinho), `Inicio`, `Cafe`, `AreaDosItensNovos` (da frente do salão até a parede norte, com a `FolgaDosItensNovos` de 0,5 m das paredes), `AreasSemItensNovos` (as peças, os móveis, as paredes de dentro, o fundo e as portas das salas), `ParedesInternas` e `ParedeDaPorta`, `ColunasInternas` (o centro das colunas dessas paredes), `MoveisDosFuncionarios`, `MoveisDoBanheiro` e `MoveisDaLimpeza`, `CartazesDaParedeNordeste`, `CartazesDaParedeNorte`, `CartazesDaParedeLeste` e `CartazesDaEntradaDoFundo` (listas de `LugarDoCartaz`) e `Obstaculos` (as peças e os móveis sólidos alinhados aos eixos; as `BancadasDePaes`, giradas, e as paredes ficam à parte). `Enfileirar(inicio, fim, paraDentro, tamanhos)` coloca móveis encostados numa parede, com o mesmo espaço entre eles e até as pontas, e lança `ArgumentException` se eles não couberem. `PisoBranco(ponto)` diz se o piso ali é branco. `PlacasDoPiso()` lista as placas de 1 m do piso, cada uma inteira ou cortada, e `SemiplanosDoPiso` dá os semiplanos do corte: o piso vai até `PisoEmbaixoDaParede` (0,3 m, o meio da parede) além de cada parede externa. `AlturaDaColisao` (6 m) é a altura das colisões das paredes e das peças. `Dividir(area, tamanhoDaPeca)` divide uma área em peças iguais que a cobrem inteira, sem espaço entre elas. `DistanciaParaFora(ponto)` diz quanto um ponto está além da parede mais próxima (a distância é a do lado mais próximo, e o sinal vem do teste do raio, que também vale para um contorno não convexo); `DentroDasParedes` usa essa distância. Uma largura fora da faixa lança `ArgumentOutOfRangeException`.
- `PecaGirada` (struct, C# pura): a base de uma peça girada no chão, que o `Retangulo` não descreve. Tem `Centro`, `Tamanho`, `Giro` (em graus, como na Unity), `Frente`, `Direita`, `Cantos` e `Envolvente` (o menor retângulo alinhado aos eixos que a envolve, usado nas áreas sem itens novos).
- `LugarDoCartaz` (struct, C# pura): o lugar de um cartaz numa parede. Recebe o ponto da parede, o lado para onde ele fica virado, a altura do ponto mais baixo, a inclinação para o lado, a escala e a camada (0, o padrão, é a mais perto da parede; a do segundo cartaz de cada dupla é 1). Calcula `Posicao` (o meio da base), `Giro`, `Rotacao` e `Cantos()`. Com o cartaz torto, o meio dele continua no ponto pedido. Valores inválidos lançam `ArgumentException`.
- `CorteDoPiso` (classe estática, C# pura): corta as placas do piso junto das paredes. `Semiplanos(contorno, folga)` dá um semiplano por parede de um contorno convexo, com o piso indo até a folga além dela; um contorno que não seja convexo, ou com valores inválidos, lança `ArgumentException`. `Classificar(placa, semiplanos)` diz se a placa fica `Fora`, `Inteira` ou `Cortada`. `Cortar(malha, naPlanta, semiplanos)` corta os triângulos de uma `Malha` (posições, normais, tangentes, UVs e triângulos) pelos semiplanos. Nos vértices novos, a posição, a normal, a tangente e o UV são interpolados, e o desenho continua no mesmo lugar, sem vértices repetidos nem triângulos sem área.
- `MontadorDoMercadinho` (só da Editor, `#if UNITY_EDITOR`): `Montar(larguraDoCorredor)`, descrito acima, com o que é conferido antes de mudar a cena. A cada montagem, liga o nível e o `PartidaDoMercadinho` ao `ControladorDaPartida`, e `ConfigurarEvolucao()` configura a experiência, as ofertas, os avisos de itens, a pausa e a barreira, sem duplicar os componentes. `ConfigurarFaxineiros` põe o `ReaparecimentoDosFaxineiros` no objeto `Nivel`, com o asset, a `Main Camera` e o grupo `Nivel/Faxineiros`, vazio na cena. `ConfigurarSangue` põe o `SangueNoChao` no objeto `Nivel/Sangue`, com o asset `Sangue`, a área dos limites da câmera da planta e a altura `AlturaDoSangue` (0,01 m), e o desenho com o material `SangueNoChao`, sem projetar sombra e desligado, e o `SangueDoJogador` no `Jogador`, ligado a ele. Os cartazes das paredes ficam em `Nivel/CartazesDasParedes`. As ofertas deles estão nas listas `OfertasDaParedeNordeste`, `OfertasDaParedeNorte`, `OfertasDaParedeLeste` e `OfertasDaEntradaDoFundo`, de oeste para leste. `CartazesDasParedes(planta)` junta cada lugar à oferta dele e dá o nome do objeto (`Cartaz_<Oferta>_<Parede>`), porque a mesma oferta pode aparecer em mais de uma parede. Nas paredes internas (`Mureta_Interna_<n>` e `Mureta_Porta`), as peças da Kenney vêm da mesma função das outras paredes (`PecasDaParede`). Os móveis ficam em `Nivel/Moveis` (`Funcionarios_<nome>`, `Banheiro_<nome>` e `Limpeza_<nome>`), cada um com uma caixa de colisão do tamanho da planta. `MoveisDasAreas(planta)` junta cada lugar aos modelos dele (`ModeloDoMovel`: o caminho, a escala, o giro, a altura da base e se fica na parede). Cada modelo é alinhado pelas malhas dele, porque alguns têm origem, giro ou escala próprios. Se a cena ainda tiver o fosso de um mapa com vão (`Nivel/Vao`), a montagem o remove. As peças sólidas são caixas de colisão com os modelos do Mini Shop repetidos por cima (`display-fruit` no hortifrúti, `display-cans` nas Ofertas, `cash-register` nos caixas, `freezer` no açougue, girados no balcão da parede leste do fundo, `freezers-standing` nas geladeiras, `shelf-end` nas bebidas, `gacha-machine` e `display-small` em frente aos caixas e `display-bread` nos pães). Cada fileira recebe o lado para onde a frente do modelo olha. As que derrubam itens (`FileiraQueDerruba`) têm uma peça para cada modelo, `<Fileira>_Peca_<n>`, cada uma com a colisão, a `PrateleiraSecreta` e a lista dela (`ItensDasPecas`); os pães (`PecaQueDerruba`) usam o giro da `PecaGirada`. As peças que não derrubam nada (`Fileira` e `Bloco`) têm uma caixa só. Cada modelo é centrado pelas malhas dele, nos eixos da peça (`Centrar`): alguns têm a origem na frente, e, numa peça girada, os limites no mundo são maiores que o desenho. `AumentarColisao` leva a colisão das paredes e das peças sólidas até a `AlturaDaColisao`, sem mudar a base nem os modelos, e cada peça que derruba itens guarda em *Altura Da Peca* a altura que a colisão dela teria (pelo menos 1 m). As gôndolas são peças `shelf-boxes` e `shelf-bags` com `PrateleiraSecreta` e sem lista própria, então usam a do nível. `ConfigurarNavegacao(planta, nivel)` (pública, chamada no fim da montagem) gera a malha de navegação do chefe da arena a partir dos colisores da geometria fixa (`GeometriaDaNavegacao`), dentro dos limites da câmera com 2 m a mais em volta, com o raio da cápsula do prefab `ChefeTutorial` mais `MargemDaNavegacao` (0,1 m) e células de `CelulaDaNavegacao` (0,03 m). Grava os dados no asset `Assets/Dados/Nivel/NavegacaoDoMercadinho` (criado se faltar, atualizado no lugar para manter a referência) e liga o `MalhaDeNavegacao` do objeto `Nivel` a ele. Antes de mudar a cena, a montagem confere que o prefab `ChefeTutorial` tem a cápsula.

**Cartazes das paredes** (`Assets/Scripts/Interface/`): `CartazDeParede` lê a imagem e o preço do asset da oferta (*Oferta*) e cria um Canvas no mundo, sem colisão nem cliques. As medidas ficam em `MedidasDoCartazDeParede` (C# pura), que também calcula a altura da base, o deslocamento e a altura ocupada de um cartaz torto, a distância de cada camada até a parede, a escala para caber entre duas alturas, contando a inclinação, e os lugares espalhados por igual num trecho de parede (`Espalhar`, que a cena não usa). O desenho tem 130 × 240 unidades, e só a conversão para metros define o tamanho. Ele é criado quando o jogo começa, então **só aparece em Play Mode**. Sem oferta, registra um erro e não desenha nada.

**Decisões técnicas:**
- O jogo não tem gravidade (o `CharacterController` só anda no plano), então a queda num vão é uma regra sobre a posição, e a descida é só visual. Hoje, nenhum nível tem vão. A regra da queda e a espera do fim da onda continuam no projeto, para outros mapas, e os testes da espera usam um nível com vão criado só na memória. O material `Vao` também continua, sem uso.
- O `CharacterController` não é empurrado por corpos cinemáticos, então o empurrão é calculado. O carrinho empurra antes de andar e a folga inclui a pele (*Skin Width*) do `CharacterController`: se o carrinho entrasse no personagem primeiro, o `CharacterController` resolveria a sobreposição empurrando o personagem, até para dentro de outra peça.
- O carrinho vira antes de encostar, e não depois de se sobrepor ao personagem. Perto do carrinho, o `CharacterController` se afasta até uma pele de distância (0,08 m, em qualquer tamanho) sem conferir o que há atrás. Conferir só a sobreposição depois do empurrão não bastava: nessa hora, o personagem já tinha entrado na outra peça e parecia livre. Por isso, entre o carrinho e o obstáculo, precisam caber o personagem, uma pele de cada lado e 0,01 m de folga.
- A medida do espaço usa uma cápsula 0,01 m menor, para não contar o que só encosta de lado, e ignora triggers, o próprio carrinho e o jogador. Superfícies a mais de 45 graus da frente, mais ou menos, não contam, porque o personagem desliza nelas. A consulta não cria lixo na memória (`NonAlloc`, com até 16 resultados). Com a lista cheia, vale como sem espaço, porque o obstáculo mais perto pode ter ficado de fora.
- As colisões das paredes, das peças e dos carrinhos têm 6 m de altura porque, com cerca de 1 m, um Carniça a partir do tamanho 1,25, mais ou menos, subia ao encostar nas paredes e peças (nos carrinhos em movimento, desde o 0,83 com as regras do jogo e desde o 0,75 no aperto contra as Ofertas, com 60 s de invulnerabilidade no teste): a parte de baixo da cápsula dele é arredondada, e o `CharacterController` ainda sobe degraus (*Step Offset*). Sem gravidade, ele continuava no alto. No tamanho 2, chegou a passar por cima das geladeiras do salão e, com a passagem do fundo mais estreita, a sair do mapa. Nos testes, zerar o *Step Offset* não bastou.
- Os carrinhos não giram: a base deles é um retângulo alinhado aos eixos.
- Os nomes `PrateleiraSecreta` e `EstadoDaPrateleira` valem para qualquer peça com o segredo, não só para prateleiras.
- O lugar do produto é conferido com um raio do personagem até ele e uma esfera em volta dele, na altura do produto e sem alcançar o chão. As consultas não criam lixo na memória (`NonAlloc`, com até 16 resultados). Com a lista de resultados cheia, o lugar não é usado, porque um obstáculo pode ter ficado de fora. Triggers, o jogador e os carrinhos são ignorados.
- Essa escolha usa os *Vaos* do nível, e não `ZonasSemItensNovos`, porque os produtos podem cair no fundo e nas portas das salas, que não recebem itens novos.
- Os itens novos têm uma área própria no nível porque o quadrado em volta do centro, usado na Arena, inclui pontos atrás das paredes, onde ninguém chega, e deixa as pontas do salão de fora. A área é um retângulo só, até a parede norte, e as zonas sem itens novos tiram dele o fundo, as portas das salas, as paredes e as peças. Por isso, o sorteio não mudou. As portas ficam de fora para os itens não aparecerem no meio da passagem. A área e a folga não entram em `ZonasSemItensNovos` porque a carne estragada também usa essas zonas.
- O piso livre do salão fica dividido entre as peças. Por isso, com uma área própria no nível, o sorteio tenta 1.000 posições por item, em vez de 100: com 100, às vezes um item da onda 3 ficava de fora. Um teste com 200 sorteios confere que tudo cabe mesmo sem coletar nada, contando os itens que já estão na cena.
- A cena é montada por código para a largura dos corredores ser fácil de testar: as medidas ficam todas na planta, e a ferramenta só as traduz para objetos.
- Cada gôndola é uma fileira de peças de prateleira, com produtos dos dois lados. Na escala ×1,6, a peça tem 1,12 m de profundidade, um pouco acima de uma gôndola real (0,8 a 1,0 m).
- As paredes chanfradas são caixas de colisão giradas. O piso vai até o meio delas: as placas que passariam disso são cortadas pelo `CorteDoPiso`, com o mesmo desenho, e não sobra buraco nem placa aparecendo por fora. A malha da Kenney não é legível; o montador lê os dados dela com `MeshUtility.AcquireReadOnlyMeshData`, e as malhas cortadas (14) ficam guardadas na cena. Uma coluna em cada canto cobre a junção das paredes, que nos chanfros não se encontram.
- A prateleira da parede leste usa o `shelf-end`, que tem produtos de um lado só e ocupa 0,64 m. As gôndolas da direita, os caixas e o café ficam a partir dela, para todos os corredores com carrinho, menos o central, terem a mesma largura.
- Na ilha, as 4 geladeiras ocupam 6,8 m e ficam com 0,1 m entre si. A colisão delas é contínua, para não sobrar passagem.
- A ilha fica no meio do espaço entre as gôndolas da direita e as 2 geladeiras da parede, com 2,05 m de cada lado, para o Carniça completar a volta até o tamanho 2,042. A posição dela (`ZDoNorteDaIlha`) não depende da parede da porta fechada. As bebidas, a prateleira da parede leste e o percurso dos carrinhos acompanham as gôndolas da direita, e os caixas ficam no lugar. Por isso, a ilha e as gôndolas dividem o espaço com a passagem dos caixas: aumentar uma passagem diminui outra.
- Os freezers e as 2 geladeiras a leste da entrada do meio encostam nas paredes, para não sobrar faixa de piso atrás deles.
- As paredes internas e a da porta fechada não entram em `Obstaculos`, que só tem peças e móveis. Elas não se sobrepõem, e `AreasSemItensNovos` as inclui à parte.
- A colisão dessas paredes tem o comprimento exato. Nas outras paredes, ela tem 0,6 m a mais, para fechar os cantos. Aqui, essa sobra estreitaria as entradas e as portas. As colunas não têm colisão.
- O banheiro e a limpeza dividem por igual o espaço a leste do fundo, e as portas ficam encostadas na divisória. Testes de caminho conferem, com corredores de 1,8, 2,1 e 2,3 m, que dá para andar do início até cada área. Com 2,1 m, também conferem a volta pelas duas entradas do fundo e a volta na ilha. Esses testes usam uma grade de 10 cm, grossa demais para tamanhos perto da largura de uma passagem. Por isso, o `PassagensDoMercadinhoTestes` anda com o `CharacterController` na cena montada, sem os carrinhos: do início até as duas salas e de volta, ao norte da ilha até 2,042 e, pelo último corredor da direita, até 2,083, com o limite desse caminho em 2,125; a entrada e a saída das salas, até 2,083, e, a partir de 2,125, o limite das portas, inclusive começando dentro; a volta na ilha, até 2,042, e o limite dela, a partir de 2,083; e a passagem dos caixas, até 2,125, e o limite dela, a partir de 2,167.
- O tamanho de cada móvel na planta vem da medida do modelo na escala usada, e um teste confere que, vistos de cima, os modelos de cada móvel ficam dentro da colisão dele. O espelho, com o mesmo tamanho do modelo na escala usada, fica com o topo no topo do desenho da parede (`ModeloDoMovel` com `ateOTopoDaParede`; `AlturaDoDesenhoDaParede` é 1 m). Assim, a parte de baixo e a prateleira dele ficam atrás da pia, e um teste confere essas medidas na cena.
- A distância dos cartazes até a parede é de 8 cm porque a dupla da parede nordeste passa pela frente da coluna ao lado da porta do banheiro, que avança mais que a parede.
- Cada balcão do fundo tem um número inteiro de freezers. O da parede leste vai até a parede norte, atrás da ponta das geladeiras, e o que fica a leste da entrada do meio termina onde ele começa. Os dois têm 0,2 m a mais que os freezers, que ficam com pequenos espaços entre si.
- A porta da entrada do mercado e a da área dos funcionários são só o modelo `wall-door-rotate`: as duas ficam fechadas. As portas do banheiro e da limpeza são aberturas, sem modelo.
- As colisões das peças de uma fileira se encostam, e as bancadas de pães encostam na parede e uma na outra. O Carniça pode ficar bem pequeno (até 1/16), então qualquer espaço entre elas viraria passagem.
- O canto sudoeste do hortifrúti entra até 0,31 m na parede diagonal, que tem 0,6 m de espessura. Assim não sobra um canto vazio atrás das verduras, e nada aparece do outro lado da parede. As gôndolas da esquerda partem de uma medida própria (x = -8,2), e o espaço ao lado das verduras fica no corredor.
- O nível não marca nenhuma área fora do fim antecipado, porque dá para andar até todas. O campo continua existindo para outros mapas.

## Convenções
- Código novo vai em `Assets/Scripts/`, dentro do namespace `ColetorDeCristais` (uma subpasta e um sub-namespace por sistema).
- Toda lógica nova tem teste EditMode em `Assets/Testes/EditMode/`. Lógica testável fica em classes C# puras, separada dos `MonoBehaviour`, para não depender de Play Mode.
- Cada `MonoBehaviour` fica sozinho em um `.cs` com o nome da classe.
- Uma branch por tarefa (ex.: `movimento-jogador`). Os commits são feitos pelo desenvolvedor.
- Nada pessoal ou externo ao jogo entra no repositório (dados pessoais, credenciais, cronogramas, datas, notas). Esse conteúdo fica em arquivos ignorados, como o `CLAUDE.local.md`.
- Cada entrega que muda o que o jogador vê ou faz ganha uma entrada no [`ATUALIZACOES.md`](ATUALIZACOES.md), com imagem ou animação quando ajudar.
- Regras para agentes: ver `CLAUDE.md`.

## Créditos e licenças
Assets de terceiros:
- Food Kit 2.0, Mini Shop 2.1 e Furniture Kit 2.0, de **Kenney** ([www.kenney.nl](https://www.kenney.nl)), sob licença [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/).
- "[Cronenberg Monster Creature](https://sketchfab.com/3d-models/cronenberg-monster-creature-joppe-monnens-b469c9fe16f84845941bffaae9a06b00)", de **Joppe Monnens**, sob licença [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), com modificações. Essa licença **exige crédito** (também na tela de créditos do jogo).
- Fonte **Oferta do Dia**, de **Eduardo Luiz Ramalho Sobreira** ([origem](https://fontesk.com/oferta-do-dia-font/)). Os termos permitem uso pessoal e comercial, mas não permitem vender nem modificar a fonte sem autorização. **Pendência:** eles não dizem se o arquivo pode ser incluído num jogo ou num repositório, e a fonte traz uma marcação que limita a incorporação. Antes de publicar o jogo ou abrir o repositório, é preciso confirmar com o autor (ver `CREDITOS.md`).

A lista completa, com origem e uso de cada pacote, está em [`CREDITOS.md`](CREDITOS.md). Todo asset de terceiros novo entra nessa lista.

## Versionamento
- `.gitignore` de Unity na raiz. A seção "Arquivos pessoais e locais" ignora `CLAUDE.local.md`, `*.local.md`, as configurações locais do Claude Code (`.claude/settings.local.json`), as pastas `Notas/` e `Rascunhos/`, os arquivos `*.notas.md`, `.env` e os arquivos de credenciais e chaves.
- `.gitattributes` com Git LFS para texturas, áudio, modelos 3D, vídeo, fontes e outros binários, e merge `unityyamlmerge` para os YAML da Unity (para usar o UnityYAMLMerge como ferramenta de merge, configure-o no Git local; sem isso o Git faz merge de texto normal).
