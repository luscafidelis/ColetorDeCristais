# Atualizações do Carne Viva

Registro do que foi entrando no jogo, em ordem: da primeira atualização (no topo) até a mais recente (no fim). Cada entrada diz o que mudou para quem joga, o que mudou por dentro e como foi validada. Os detalhes técnicos de cada sistema ficam no [README](README.md).

As imagens ficam em [`docs/atualizacoes/`](docs/atualizacoes/) e são versionadas com Git LFS. As animadas são PNG animado (APNG): os navegadores e a pré-visualização de Markdown do VS Code mostram a animação. A exibição no GitHub (arquivos em LFS) ainda não foi conferida.

---

## 1. Projeto e base de desenvolvimento

**Para quem joga:** ainda nada jogável.

**Por dentro:**
- Projeto Unity 6.3 LTS (6000.3.28f1) com URP ("Universal 3D"), para Windows.
- Repositório Git com `.gitignore` de Unity e Git LFS para binários (texturas, áudio, modelos, vídeo, fontes).
- Código do jogo no assembly `ColetorDeCristais` e testes EditMode no assembly `ColetorDeCristais.Testes.EditMode`.
- `README.md` e `CLAUDE.md` com as regras do projeto.

**Validação:** 2 testes EditMode passando, só para provar que a estrutura de testes funciona.

---

## 2. Atributos e modificadores

**Para quem joga:** nada visível ainda. Esta é a base para os cristais mudarem o personagem (ex.: mais velocidade).

**Por dentro** (`Assets/Scripts/Atributos/`, C# puro):
- `Atributo`: tem um valor base, uma lista de modificadores e um valor final. Também pode ter limites mínimo e máximo, que são opcionais.
- Três tipos de modificador, sempre aplicados nesta ordem: **plano**, **percentual aditivo** e **percentual multiplicativo**.
- Um modificador pode ser **permanente** ou **temporário**, com duração em segundos.
- Regra para temporários do mesmo grupo (ex.: o mesmo tipo de cristal coletado de novo): **o tempo reseta e os efeitos se somam**.

**Validação:** 62 testes EditMode passando. Eles cobrem a ordem de aplicação, valores negativos, limites, expiração e a renovação por grupo.

---

## 3. Arena e personagem que anda

**Para quem joga:** uma arena de 20×20 m vista de cima por uma câmera fixa inclinada a 60°. O personagem (cápsula azul, com um "nariz" branco que mostra a frente) anda com **WASD/setas** ou com o **analógico esquerdo** do gamepad, a 3,5 m/s, e gira suavemente para a direção do movimento. As muretas seguram o personagem dentro da arena.

![Arena vista pela câmera fixa, com o personagem no meio](docs/atualizacoes/arena.png)

**Por dentro** (`Assets/Scripts/Movimento/`):
- `CalculadoraDeMovimento` (C# pura): transforma a entrada em deslocamento (a diagonal não é mais rápida que as retas), calcula o ângulo alvo e gira pelo caminho mais curto.
- `MovimentoDoJogador` (`MonoBehaviour` fino): lê a ação `Player/Move` do Input System e move o personagem com um `CharacterController`.
- A velocidade do personagem já é um `Atributo`, pronta para receber modificadores.
- Nova cena `Assets/Scenes/Arena.unity`, que passa a ser a cena do build.

**Validação:** 84 testes EditMode passando. Em Play Mode, o personagem parou nas quatro muretas. Teste manual jogando; o controle por gamepad não tem teste confirmado.

---

## 4. Cristais coletáveis

**Para quem joga:** cristais ciano em forma de losango esticado, girando e flutuando. Ao encostar, o personagem coleta o cristal, que some na hora. A arena tem 5 cristais: um no centro, coletado assim que o jogo começa, e um perto de cada canto. Ainda não há efeito, som nem contagem na tela.

![Cristais na arena, girando e flutuando](docs/atualizacoes/cristais-na-arena.png)

O personagem andando até um cristal do canto, coletando, e seguindo para o próximo:

![Animação: o personagem anda até o cristal do canto superior direito, coleta e desce até o cristal do canto inferior direito](docs/atualizacoes/movimento-e-coleta.png)

**Por dentro** (`Assets/Scripts/Cristais/`):
- `DefinicaoCristal` (ScriptableObject): os dados de um tipo de cristal (identificador, nome e lista de efeitos). O asset `CristalBase` está em `Assets/Dados/Cristais/`.
- `EfeitoDeCristal`: ponto de extensão para os efeitos futuros. Ainda não existe nenhum efeito.
- Prefab `Assets/Prefabs/Cristal.prefab`: um trigger na raiz e o visual animado num filho.
- Lógica pura e testada:
  - `EstadoDeColeta`: só o jogador coleta, e só uma vez.
  - `ContadorDeColeta`: total e quantidade por tipo, guardados em `ColetorDoJogador.Contador`.
  - `CalculadoraDeFlutuacao`: o giro e a flutuação.

**Validação:** 106 testes EditMode passando. Em Play Mode, o cristal do centro foi coletado ao iniciar, e um cristal de canto foi coletado com o personagem sobre ele. Teste manual jogando.

---

## 5. Visual de supermercado: comidas e arena da Kenney

**Para quem joga:** os itens coletáveis passaram a ser **comidas** com cerca de 0,8 m, que giram e flutuam como os cristais: carne crua no centro, peixe nos cantos noroeste e sudeste e coxa nos cantos nordeste e sudoeste. A arena ganhou **piso em placas e paredes de supermercado**. A coleta e o tamanho da arena (20×20 m) não mudaram.

**Por dentro:**
- Modelos do Food Kit e do Mini Shop, da Kenney (licença CC0), em `Assets/Terceiros/Kenney/`, com a licença original. Créditos em `CREDITOS.md`.
- Cada comida é uma *Prefab Variant* do `Cristal` (`Comida_Carne`, `Comida_Peixe`, `Comida_Coxa`): herda o trigger, a coleta e a animação, e troca só o visual.
- Colisão e visual separados: os cubos da arena continuam segurando o jogador, mas com o desenho desligado. O que aparece é o prefab `ArenaVisualKenney`, com 400 placas de piso, 80 paredes e 4 colunas.

**Validação:** 115 testes EditMode passando. Em Play Mode, as paredes seguraram o personagem no limite da arena, a carne do centro foi coletada ao iniciar e uma coxa de canto foi coletada com o personagem sobre ela, sem erros no Console.

---

## 6. O montrengo

**Para quem joga:** o personagem deixou de ser uma cápsula e virou o **montrengo**, um monstro de carne com olhos em antenas e a boca virada para a frente, com cerca de 2 m de largura e 1,6 m de altura. Parado, ele **pulsa** devagar (±4%, um pulso por segundo). Andando, **estica e achata** no ritmo do passo (até 10%) e **se inclina** até 12° na direção do movimento. Só o desenho mudou: a colisão, o movimento e a coleta continuam os mesmos.

![O montrengo no centro da arena de supermercado, com as comidas nos cantos](docs/atualizacoes/montrengo-na-arena.png)

**Por dentro:**
- Modelo "Cronenberg Monster Creature", de Joppe Monnens, sob licença CC BY 4.0, que **exige crédito**. Fica em `Assets/Terceiros/JoppeMonnens/CronenbergMonster/`, com a atribuição e a lista de modificações (texturas em 1K, mapas combinados para o URP, materiais recriados). Créditos em `CREDITOS.md`.
- Prefab `VisualMontrengo`: o modelo com o pivô nos pés, filho do `Jogador`. O desenho da cápsula foi desligado, e o colisor é o mesmo.
- Animação procedural em C# puro (`Assets/Scripts/Animacao/`): a `CalculadoraDeDeformacao` calcula o pulso, o esticar e achatar (preservando o volume) e a inclinação a partir da velocidade, e a `DeformacaoProcedural` aplica o resultado no visual. Os valores podem ser ajustados no Inspector.

**Validação:** 136 testes EditMode passando. Em Play Mode, parado, o pulso ficou em ±4%. Andando, o corpo achatou (0,975 na altura e 1,013 na largura) e se inclinou 12° para o lado do movimento, sem erros no Console. Teste jogando com o teclado não confirmado.

---

## 7. Coxa que acelera

**Para quem joga:** a coxa é o primeiro item com efeito. Ao pegar uma coxa, o personagem fica **30% mais rápido por 5 segundos**. Quando esse efeito acaba, fica um bônus **permanente de +0,3 m/s**. Pegar outra coxa durante o efeito soma mais 30% e reinicia os 5 segundos, e os bônus permanentes de cada coxa entram juntos no fim. Na velocidade base, isso dá 4,55 m/s por 5 s e depois 3,8 m/s. Carne e peixe continuam sem efeito. Ainda não há indicação na tela de que o efeito está ativo.

O personagem pega a coxa do canto superior direito e desce até o peixe, mais rápido:

![Animação: o personagem pega a coxa do canto superior direito e desce acelerado até o peixe do canto inferior direito](docs/atualizacoes/coxa-velocidade.png)

**Por dentro:**
- `Atributo` ganhou **modificadores agendados** (`AgendarAoFimDoGrupo`): eles ficam fora do cálculo até o grupo de temporários acabar.
- `BonusDeAtributo` (C# puro): um bônus de item com parte temporária e parte permanente, que entra junto ou só no fim do temporário.
- `EfeitoDeVelocidade`: o primeiro efeito concreto de `EfeitoDeCristal`. Ele aplica o bônus em `MovimentoDoJogador.Velocidade`.
- Novos assets: a definição `Coxa` e o efeito `VelocidadeCoxa`, com os valores ajustáveis no Inspector. A variante `Comida_Coxa` usa a definição `Coxa`.

**Validação:** 156 testes EditMode passando, incluindo o cenário da coxa (uma coxa, duas seguidas e coxa depois do fim do efeito). Em Play Mode, com o personagem posicionado sobre as coxas, a velocidade foi de 3,5 para 4,55 m/s, depois para 3,8 m/s no fim do efeito, para 4,94 m/s com a segunda coxa e para 4,1 m/s no fim. O teste jogando com o teclado ainda não foi feito.

---

## 8. Investida e café

**Para quem joga:** a primeira habilidade ativa. Na arena há uma xícara de café (por enquanto ao norte do centro). Pegar o café **libera a investida**: com **Espaço** no teclado ou o **gatilho direito** no gamepad, o personagem avança em linha reta a **5 vezes a velocidade de movimento por 0,25 s**. Na velocidade base, isso dá **4,375 m**. Com a coxa ativa, a investida vai mais longe. A direção é a do controle; sem direção, o personagem avança para onde está virado. As paredes param a investida. Depois de usar, é preciso esperar **5 s** (contados desde o início) para usar de novo. Durante o avanço, o montrengo **estica 30% para a frente** e afina, mantendo o volume. Ainda não há indicação na tela da recarga nem de que a investida foi liberada.

O personagem anda um pouco para a direita, para e dá uma investida, esticando para a frente:

![Animação: o montrengo anda um pouco para a direita, para e avança rápido mais de 4 metros, esticado na direção do avanço](docs/atualizacoes/investida.png)

**Por dentro:**
- Novo sistema `Habilidades`: `Investida` (C# puro) guarda liberação, avanço e recarga e calcula o deslocamento de cada quadro. A distância é exata em qualquer taxa de quadros. `InvestidaDoJogador` aplica o deslocamento no `CharacterController`, que trata as colisões.
- Valores no ScriptableObject `DefinicaoInvestida` (asset `Investida`): multiplicador 5, duração 0,25 s, recarga 5 s.
- Novo efeito de coletável `EfeitoLiberarInvestida`, usado pela definição `Cafe`, e a variante `Comida_Cafe`, com a xícara do Food Kit.
- Nova ação `Player/Investida` no Input System (Espaço e gatilho direito).
- `MovimentoDoJogador` ganhou `Suspenso`, para não mover o personagem durante a investida, e `LerEntrada()`, que lê o controle no quadro do botão. A `DeformacaoProcedural` ganhou o esticamento da investida.

**Validação:** 190 testes EditMode passando, incluindo a distância de 4,375 m, o último quadro, a recarga desde o início, a investida mais longa com bônus de velocidade e o esticamento com volume preservado. Em Play Mode, pela CLI: antes do café a investida não começa; depois de coletar o café, ela começa e percorre 4,375 m; durante a recarga não começa de novo e, passados 5 s, começa; partindo a 2,5 m da mureta leste, ela para encostada na mureta. A investida também foi testada jogando com o teclado. O teste com gamepad ainda não foi feito.

---

## 9. Ímã e rosquinha

**Para quem joga:** a primeira habilidade passiva. Na arena há uma rosquinha (por enquanto ao sul do centro). Pegar a rosquinha **libera o ímã** até o fim da partida: sem apertar nada, os itens perto do personagem são puxados até ele e coletados. O puxão começa devagar e **acelera** conforme o item se aproxima. A força depende do item:
- **Cristais de experiência** (pequenos losangos ciano, com 1/4 do tamanho do cristal original; quatro na arena, por enquanto sem efeito): de até **3 m**, chegando a **6 m/s**.
- **Carne, peixe e coxa:** um terço disso, de até **1 m** e até **2 m/s**. Como a coleta já acontece a cerca de 1 m, na prática quase não se nota.
- **Café e rosquinha** não são puxados.

Nada atravessa paredes: um item com algo sólido no caminho fica parado. Ainda não há efeito visual do ímã nem indicação na tela de que ele foi liberado.

Com o ímã liberado, o personagem desce na direção dos dois cristais de experiência, que vêm até ele de lados opostos:

![Animação: o montrengo anda um pouco para baixo, para, e dois pequenos losangos ciano deslizam de lados opostos até ele, cada vez mais rápido, e somem ao encostar](docs/atualizacoes/ima.png)

**Por dentro:**
- Ímã no sistema `Habilidades`: `Ima` (C# puro) diz quem está no raio e para onde cada item vai a cada quadro, com uma solução exata do movimento, que não depende da taxa de quadros. `ImaDoJogador` move os cristais e verifica, com um `Linecast`, se o caminho até o jogador está livre.
- Valores no ScriptableObject `DefinicaoIma` (asset `Ima`), com dois níveis (completo e reduzido) e a aceleração.
- `DefinicaoCristal` ganhou `AtracaoDoIma` (`Completa`, `Reduzida` ou `Nenhuma`), e `CristalColetavel` ganhou a lista `Ativos`.
- Novo efeito `EfeitoLiberarIma`, a definição `Rosquinha` e a variante `Comida_Rosquinha`, com o donut do Food Kit. Nova definição `Experiencia` e variante `Cristal_Experiencia` (o visual do `Cristal` em 1/4 do tamanho, com o mesmo trigger) para os cristais ciano.

**Validação:** 212 testes EditMode passando, incluindo o alcance, a aceleração, os casos em que o ímã não puxa (bloqueado, item coletado, sem definição, nível `Nenhuma`, fora do raio), o caminho igual com um quadro grande ou muitos pequenos, o item que para no jogador sem passar dele e a escolha dos níveis. Em Play Mode, pela CLI: antes da rosquinha, um cristal a 2,6 m não se mexe; depois dela, ele vem e é coletado; com um bloco entre o cristal e o personagem, ele fica parado, e é puxado e coletado quando o bloco sai; o café a 2 m não se mexe. O ímã também foi testado jogando com o teclado. O teste com gamepad ainda não foi feito.

---

## 10. Ondas, cronômetro e chefes

**Para quem joga:** a partida agora tem um objetivo: **sobreviver até o tempo acabar**. Cada arena tem **3 ondas de 2 minutos**, e o cronômetro regressivo fica no topo da tela. Quando o tempo de uma onda acaba, vem o **chefe da onda**; na terceira, vem o **chefe da arena** no lugar dele. Os chefes ainda não existem, então por enquanto aparece só a mensagem, e **qualquer tecla** conta como chefe derrotado. Enquanto a mensagem está na tela, o personagem fica parado e nada é coletado; uma investida em andamento para ali.

![O cronômetro em 0:00 no topo e a mensagem "Chefe da onda 1!" no centro da arena, com a instrução para apertar qualquer tecla](docs/atualizacoes/chefe-da-onda.png)

A cada nova onda, os itens que sobraram continuam lá e **entram itens novos em lugares sorteados**: as mesmas comidas da primeira onda, os cristais de experiência **em dobro** (8 na segunda onda, 16 na terceira) e um café ou uma rosquinha. Vencer o chefe da arena mostra "Arena concluída!", e qualquer tecla recomeça a arena do zero. A derrota já está prevista para quando o personagem ficar sem vida, mas a vida ainda não existe, então por enquanto não dá para perder.

![A arena cheia de itens na terceira onda, com a mensagem "Arena concluída!" e a instrução para recomeçar](docs/atualizacoes/arena-concluida.png)

**Por dentro:**
- Novo sistema `Partida`: `CicloDaPartida` (C# puro) controla a onda, o cronômetro e as fases (onda, chefe da onda, chefe da arena, vitória, derrota). `ComposicaoDaOnda` diz quantos itens cada onda traz e `GeradorDePosicoes` sorteia onde eles entram, a 1,5 m do jogador e dos outros itens e a 2 m das paredes.
- Valores no ScriptableObject `DefinicaoPartida` (asset `Partida`).
- `ControladorDaPartida` liga e desliga o jogador, escuta qualquer tecla e recarrega a cena para recomeçar. `MensagensDaPartida` é uma interface mínima e provisória, até o HUD completo.
- `CristalColetavel` só coleta com o `ColetorDoJogador` ligado e também coleta no `OnTriggerStay`, para o item que já encostava no jogador travado.
- `Investida.Cancelar()`: o `InvestidaDoJogador` desligado interrompe a investida, em vez de terminá-la quando volta.

**Validação:** 255 testes EditMode passando, incluindo o fim do tempo igual em 1, 30 ou 60 quadros por segundo, a sequência de ondas e chefes, a vitória, a derrota, o recomeço, a formatação do cronômetro, a investida cancelada, a quantidade de itens por onda e as distâncias das posições sorteadas. Em Play Mode, pela CLI, adiantando o cronômetro: no fim da onda 1 aparece o chefe e o personagem fica travado (posto sobre um cristal, não coleta); a onda 2 começa com 120 s e 14 itens novos (1 de habilidade, 5 comidas e 8 cristais), a pelo menos 1,5 m uns dos outros; depois da 3ª onda vem o chefe da arena e depois a vitória; a derrota, chamada direto, mostra a mensagem; nos dois casos a arena recomeça do zero. Uma investida começada no fim da onda parou em 0,95 m (de 4,38 m) e não continuou depois do chefe; um item posto sob o jogador travado não foi coletado durante a mensagem e foi coletado assim que a onda seguinte começou. Numa 3ª onda sem nada coletado antes, entraram os 22 itens novos (46 na arena). O teste jogando com teclado ou gamepad ainda não foi feito.

---

## 11. O minimercado (arena 0)

**Para quem joga:** o jogo agora começa num **minimercado**, a arena 0, que serve de tutorial. O montrengo nasce no **açougue**, ao sul. Ao norte ficam **3 corredores** entre prateleiras, cada um com um **carrinho de compras** que vai e volta e **empurra** quem estiver na frente. Depois deles vem um **vão de 3 m** na largura toda do mercado. **Cair no vão é fim de jogo**. Para atravessar, é preciso pegar o **café** no fim do corredor do meio e usar a **investida** perto da borda (a até 1,375 m dela na velocidade base, a até 2,69 m com a coxa ativa). Do outro lado fica a **área bônus**, com a rosquinha e 10 cristais de experiência. O mercado tem uma onda só de 2 minutos, e depois dela vem o chefe da arena (por enquanto só a mensagem). A planta é provisória.

![O mercado visto de cima: o açougue embaixo, os três corredores com carrinhos, o vão escuro e a área bônus junto da parede do fundo](docs/atualizacoes/mercado.png)

![O montrengo usa a investida perto da borda e atravessa o vão até a área bônus, enquanto os carrinhos andam nos corredores](docs/atualizacoes/investida-no-vao.png)

Há também um **segredo**: uma investida contra uma prateleira derruba um produto no corredor (lata, refrigerante, garrafa ou biscoito), uma vez por prateleira. O produto é coletado e contado, mas ainda não tem efeito.

**Por dentro:**
- Nova cena `Mercado`, a primeira do build; a `Arena` continua como a segunda.
- Novo sistema `Nivel` (C# puro): `Retangulo` (áreas no chão), `VaiEVem` (posição dos carrinhos pelo tempo acumulado), `Empurrao` (quanto o carrinho empurra o personagem), `RegraDeQueda` (cai quem está sobre o vão fora de uma investida) e `EstadoDaPrateleira` (o segredo, uma vez por prateleira, e onde o produto cai).
- Componentes `ControladorDoNivel` (queda, que leva à derrota da partida), `CarrinhoVaiEVem`, `PrateleiraSecreta` e `ImpactoDaInvestida`. Valores no ScriptableObject `DefinicaoNivel` (asset `Mercado`); a partida do mercado é o asset `PartidaTutorial`, com 1 onda.
- O `GeradorDePosicoes` agora respeita áreas proibidas: os itens novos não entram nos vãos, nas prateleiras nem na área bônus.
- `InvestidaDoJogador.AplicandoInvestida` diz quando uma batida veio da investida.

**Validação:** 310 testes EditMode passando, incluindo:
- a travessia do vão com a investida do jogo, conferida a 30, 60 e 144 quadros por segundo: atravessa a partir de 1,37 m da borda, cai a partir de 1,38 m, e atravessa de mais longe com a coxa;
- a queda, o vai e vem igual em qualquer taxa de quadros e o empurrão (na frente, na quina, de lado e na volta);
- as prateleiras (só na investida, uma vez só, produto longe do personagem) e as áreas proibidas do sorteio.

Em Play Mode, pela CLI:
- uma investida a 0,2 m da borda atravessou e terminou em z = 8,17;
- uma investida a 1,5 m da borda e uma entrada andando no vão terminaram em "Derrota", com o personagem afundando, e qualquer tecla recomeçou o mercado;
- uma investida contra uma prateleira derrubou uma lata 1,5 m ao lado do personagem; a segunda investida e um encontrão andando não derrubaram nada;
- os três carrinhos empurraram o personagem até o fim do percurso, sem tirá-lo do chão;
- o fim do tempo levou ao chefe da arena e depois à vitória, e os carrinhos pararam fora da onda.

O teste jogando com teclado ou gamepad ainda não foi feito.

---

## 12. Montrengo que cresce, tranco dos carrinhos e contorno

**Para quem joga:** o montrengo agora **começa com 1/3 do tamanho** (cerca de 0,67 m) e **cresce comendo carne crua**: cada carne soma 1/6, sem limite. A carne do ponto de partida já o leva a 1/2. Os outros itens não mudam o tamanho.

![O mercado visto de cima: o montrengo pequeno no açougue, com o anel ciano da investida em volta, e as comidas, o café e a rosquinha com contorno preto](docs/atualizacoes/mercado-contorno-e-anel.png)

- **Tranco do carrinho:** ser atingido por um carrinho dá uma **batida**. O montrengo **encolhe 1/6**, é **jogado 3 m** na direção do carrinho e fica 1 s piscando, sem levar outra. Se o tamanho ficar **abaixo de 1/16**, é derrota. Uma batida perto do fim do corredor pode jogá-lo no vão, e ele cai.
- **Carne estragada:** cada batida que não derrota tem **33% de chance** de derrubar uma carne verde-acinzentada, que sobe e cai no lugar da batida. Ela recupera parte do que foi perdido: **+1/12**, metade da carne crua.
- **Queda dos produtos:** o produto derrubado de uma prateleira sai do alto dela e cai em arco até o corredor. Enquanto cai, não pode ser coletado.
- **Fim antecipado no mercado:** coletar todos os itens deste lado do vão **encerra a onda na hora** e chama o chefe da arena. Os itens da área bônus não contam. Na Arena, a onda continua indo até o fim do tempo.
- **Anel da investida:** um anel ciano fino no chão, em volta do montrengo, aparece quando a investida está pronta. Ele some durante o avanço e a recarga e dá um pulso quando ela volta.
- **Contorno:** o montrengo e os itens coletáveis (menos os cristais de experiência) têm um **contorno preto fino**, que aparece **através das prateleiras**. Assim dá para achar o montrengo pequeno e os itens escondidos.

O modelo do chefe do mercado (o "Meat Monstrosity", de Lu1X-F34) entrou no projeto nesta atualização, ainda sem aparecer no jogo; ele passa a aparecer na atualização 14.

**Por dentro:**
- Novo sistema `Corpo`: `RegraDeTamanho`, `Tranco`, `Invulnerabilidade`, `DanoNoCorpo` e `SorteioDeDrop` (C# puro), valores no ScriptableObject `DefinicaoCorpo` (asset `Corpo`) e o componente `CorpoDoJogador`. O tamanho é um `Atributo`, que escala o `Jogador` inteiro (desenho e colisão). A carne crua soma um modificador pelo novo efeito `EfeitoDeTamanho`.
- `CarrinhoVaiEVem` chama `CorpoDoJogador.ReceberBatida` quando empurra, e o raio do empurrão acompanha a escala do personagem. Os carrinhos laterais vão até z = 2 (6 m de percurso); o do meio, até z = 0,5, antes do café.
- `TrajetoriaDeQueda` (C# puro) e `QuedaDoItem` fazem o arco dos produtos e da carne estragada.
- `RegraDoFimAntecipado` (C# puro) e `CicloDaPartida.EncerrarOnda()`. Ficam ligados só no asset `PartidaTutorial`; a área bônus é uma área ignorada no asset `Mercado`.
- `MalhaDeAnel` e `PulsoDoIndicador` (C# puro) e o componente `IndicadorDaInvestida`, num filho do `Jogador`.
- Novo sistema `Contorno`: a Renderer Feature `ContornoRendererFeature` desenha, numa máscara, a silhueta dos objetos com `ContornoDoObjeto`, sem teste de profundidade, e pinta o contorno em volta dela (shader `Hidden/ColetorDeCristais/Contorno`). O assembly do jogo agora referencia o URP.
- Modelo do chefe em `Assets/Terceiros/Lu1X-F34/MeatMonstrosity/` (CC BY 4.0, em [`CREDITOS.md`](CREDITOS.md)), com o prefab `VisualChefeTutorial` e o controlador de animação `ChefeTutorial`.

**Validação:** 419 testes EditMode passando, incluindo:
- o tranco com a distância exata em qualquer taxa de quadros;
- a invulnerabilidade e a derrota por tamanho;
- o sorteio da carne estragada perto de 33% em 30 mil sorteios;
- o arco da queda;
- o fim antecipado (área bônus, borda dela, item caindo e onda encerrada em cada fase);
- a malha e o pulso do anel;
- a espessura do contorno em várias resoluções.

Em Play Mode, pela CLI:
- **Tamanho:** o montrengo começou em 1/3 e foi a 1/2 com a carne, com os pés no chão. No tamanho pequeno, ainda coletou os itens, foi empurrado pelos carrinhos e atravessou o vão com a investida.
- **Batidas:** três batidas seguidas levaram o tamanho de 0,5 a 0,333 e 0,167 e depois à "Derrota". A batida no fim do corredor lateral jogou o montrengo no vão; no corredor do meio também.
- **Queda e carne estragada:** um produto caiu do alto da prateleira até o corredor e só então foi coletado. Uma carne estragada derrubada pela CLI (sem depender do sorteio) caiu no chão e, coletada, somou 1/12.
- **Fim antecipado:** coletar os 10 itens deste lado do vão levou ao chefe da arena com 88 s ainda no relógio, com os 11 da área bônus no lugar.
- **Anel:** escondido antes do café, ele apareceu com a investida liberada, sumiu na recarga e voltou no fim dela. Com o tempo desacelerado, o pulso foi de 1 a 1,3 e voltou a 1 em 0,3 s.
- **Contorno:** pela câmera do jogo, o contorno apareceu nos itens e no montrengo e, com o montrengo dentro de uma fileira de prateleiras, apareceu por cima delas.
- **Chefe:** o modelo foi conferido só em fotos do prefab, fora das cenas do jogo.

O mercado também foi jogado pelo desenvolvedor durante os ajustes (a distância do tranco e o percurso dos carrinhos mudaram a partir disso). O teste com gamepad ainda não foi feito.

---

## 13. HUD

**Para quem joga:** a tela agora tem uma **HUD**:
- **Onda e tempo** no topo, como antes.
- **Itens que faltam**, no canto superior esquerdo, só no mercado: "Itens: N" conta os itens deste lado do vão que ainda faltam para o fim antecipado da onda (os da área bônus não contam). Na Arena, o contador não aparece.
- **Habilidades**, no canto inferior esquerdo: um ícone para a **investida** (ciano) e outro para o **ímã** (rosa). Antes do café e da rosquinha, os ícones ficam cinza e apagados. Depois de usar a investida, o ícone dela escurece e vai enchendo de baixo para cima durante os 5 s de recarga. O anel no chão continua.
- As mensagens de chefe, vitória e derrota continuam no centro.

![O mercado com a HUD: "Itens: 9" no canto superior esquerdo, "Onda 1/1 1:53" no topo e, no canto inferior esquerdo, o ícone ciano da investida pela metade da recarga e o ícone rosa do ímã](docs/atualizacoes/hud-mercado.png)

**Por dentro:**
- Novo sistema `Interface` (`Assets/Scripts/Interface/`): `IndicadorDeHabilidade` e `EstadoDaHabilidade` (C# puro) e o componente `HudDaPartida`, que substitui a interface mínima `MensagensDaPartida` (mesmo GUID, então as cenas continuam apontando para ele). A HUD é uGUI criada pelo código, com o `Text` legado e ícones de formas e letras simples até haver arte.
- `RegraDoFimAntecipado.ItensQueFaltam` conta os itens que faltam; o `ControladorDaPartida` guarda a contagem em `ItensQueFaltam`, e o fim antecipado passa a ser essa contagem igual a zero.
- `Investida.RecargaTotal` guarda a recarga da última investida, para a HUD calcular quanto já recarregou.

**Validação:** 457 testes EditMode passando, incluindo:
- o estado dos ícones (bloqueado, pronto, recarga enchendo e valores inválidos);
- a contagem de itens que faltam (área bônus, item caindo, sem áreas);
- os textos do contador e das mensagens;
- a recarga total da investida.

Em Play Mode, pela CLI:
- **Mercado:** no início, "Itens: 9" e os dois ícones cinza. Com a investida e o ímã liberados pela CLI, os ícones ficaram coloridos. Logo depois de uma investida, o véu do ícone cobria quase tudo; com 2,46 s de recarga restantes, cobria a metade de cima (a captura); no fim da recarga, sumiu. Coletar uma coxa levou o contador de 9 para 8.
- **Arena:** o contador não aparece, os ícones começam cinza e a onda aparece como "Onda 1/3".

O teste com teclado e gamepad de verdade ainda não foi feito.

---

## 14. Chefe no mercado

**Para quem joga:** no mercado, quando a onda acaba (pelo tempo ou pelo fim antecipado), o **chefe aparece**: o Meat Monstrosity, com cerca de 3 m de altura, fica parado na ponta norte do salão, logo antes do vão, virado para a câmera, junto com a mensagem "Chefe da arena!". Ele ainda não luta: não anda, não tem colisão nem dano, e qualquer tecla continua contando como vitória. Depois da tecla, ele some e aparece "Arena concluída!".

![O mercado na vez do chefe: o Meat Monstrosity vermelho parado antes do vão e a mensagem "Chefe da arena!" no centro](docs/atualizacoes/chefe-no-mercado.png)

**Por dentro:**
- Novo componente `ApresentacaoDoChefe`, no objeto `Partida` do mercado: liga o objeto do chefe só na vez de um chefe (`DeveAparecer(ciclo)`, que usa `CicloDaPartida.EmChefe`) e o desliga no resto da partida. Ligar o objeto reinicia a animação no estado `Parado`.
- Na cena `Mercado`, a instância `ChefeTutorial` do prefab `VisualChefeTutorial`, guardada desligada, em (0; 0; 2,6), girada 180°. A cena `Arena` não tem chefe.

**Validação:** 457 testes EditMode passando, incluindo os 7 do chefe: ele aparece no fim do tempo, no fim antecipado e no chefe da onda, e não aparece durante a onda, na vitória nem na derrota.

Em Play Mode, pela CLI, no mercado: com o tempo da onda adiantado, o estado passou a "Chefe da arena" e o chefe apareceu na animação `Parado` (a captura); depois de `Continuar()`, que faz o mesmo que a tecla, veio a vitória e o chefe sumiu. O teste com teclado de verdade ainda não foi feito.

---

## 15. Tema: Carne Viva

**Para quem joga:** o jogo agora se chama **Carne Viva**, e o personagem é **o Carniça**.
- O mundo ficou **pastel claro**: piso, paredes, prateleiras, carrinhos, comidas e produtos da Kenney estão mais claros e menos saturados.
- A **carne** ficou **escura e realista**: o Carniça e o chefe estão num vermelho-carne mais fechado, puxado para o bordô, e brilham menos.
- O **contorno** do Carniça e dos itens passou de preto para **bordô**.
- O minimercado virou o **Mercadinho**.
- Na HUD, a investida virou **Bote** (ícone vermelho-carne), o ímã virou **Faro** (ícone verde-gosma) e o contador de itens virou **"Comida: N"**.
- O anel ciano da investida, os cristais de experiência e a carne estragada continuam com as cores de antes.

![O Mercadinho em tons pastel claros, com o Carniça bordô no açougue, contorno bordô nas comidas e, na HUD, "Comida: 9" e os ícones do Bote e do Faro](docs/atualizacoes/tema-carne-viva.png)

**Por dentro:**
- Novo sistema `Tema` (`Assets/Scripts/Tema/`): `PaletaDoTema`, com as cores decididas (sangue #5A0F14, carne #8E3B3B, gosma #6B7A3A, contorno #4A0D14 e a tinta da carne #B06A6A), e `PaletaPastel`, a conversão para o pastel do mundo (C# puro).
- Nova ferramenta só da Editor, `GeradorDeTexturasPastel`: grava as texturas pastel do Mini Shop e do Food Kit em `Assets/Materiais/Pastel/` e remapeia o material `colormap` dos 230 modelos para os materiais pastel. Os arquivos da Kenney não mudam.
- Materiais `Montrengo_Corpo`, `Chefe_Carne1` e `Chefe_Carne2` com tinta #B06A6A e menos brilho; `Montrengo_Osso` só com menos brilho. A cor do contorno está nas duas configurações de renderização (`PC_Renderer` e `Mobile_Renderer`).
- A cena `Mercado` virou `Mercadinho.unity` e o nível, `Mercadinho.asset`. O nome do produto (`productName`) e `InformacoesDoProjeto.Nome` são "Carne Viva". O código continua no namespace `ColetorDeCristais`, e os scripts, prefabs e materiais do personagem continuam com "montrengo" no nome.

**Validação:** 465 testes EditMode passando, incluindo os 8 do tema (a conversão para pastel e as cores da paleta).

Em Play Mode, pela CLI, no Mercadinho: a captura mostra o mundo pastel, o Carniça e o contorno bordô e a HUD com "Comida: 9", Bote e Faro (as duas habilidades liberadas pela CLI para os ícones aparecerem coloridos). O chefe com a nova cor e o jogo com teclado de verdade ainda não foram conferidos.

---

## 16. Mapa de teste do Mercadinho

**Para quem joga:** um mapa de teste do Mercadinho em escala de supermercado real, para experimentar a planta nova antes de ela entrar no jogo. Ele fica fora do jogo final: abre-se pela Editor.
- O salão tem a frente com os cantos chanfrados e a entrada no meio, fechada.
- O Carniça começa na ilha de **Ofertas**, entre dois balcões; o de cima encosta no vão.
- O salão tem o **hortifrúti** no canto da frente, à esquerda, **duas gôndolas** à esquerda, **três** à direita, com bebidas na ponta de cada gôndola, e **três caixas** perto da frente, cada um com uma máquina de chiclete e um display pequeno em frente.
- Na frente, pães à esquerda da entrada e flores à direita; geladeiras na parede oeste do salão.
- Os corredores têm 2,1 m, com um **carrinho em cada corredor** (6).
- O **café** fica no fim do corredor do meio dos três da direita, antes do vão.
- O vão não vai de parede a parede: na ponta oeste, uma parede com uma porta fechada separa o salão do fundo.
- Depois do vão fica o **açougue e frios**, a área bônus, mais estreito que o salão, com a rosquinha e os cristais de experiência. Geladeiras e balcões de freezers o fecham, e a única entrada, pelo vão, fica em frente ao corredor central.
- O piso é de madeira no salão e branco no açougue, e colunas cobrem os cantos das paredes.
- As regras são as mesmas do Mercadinho (1 onda, fim antecipado, carrinhos, vão e chefe parado). As prateleiras têm o tamanho de antes; os caixas são maiores (×1,6) e os carrinhos e freezers, menores (×2 e ×1). Com corredores de 2,1 m, o Carniça passa ao lado de um carrinho até o tamanho 0,7.

![O mapa de teste do Mercadinho em Play Mode: a ilha de Ofertas com o Carniça abaixo do vão, o hortifrúti, as gôndolas, os caixas, os carrinhos nos corredores e o açougue depois do vão](docs/atualizacoes/mercadinho-teste.png)

**Por dentro:**
- Cena `Assets/Scenes/MercadinhoTeste.unity`, fora do Build Profile, com o asset de nível `MercadinhoTeste`. A cena e o asset `Mercadinho` não mudam.
- `PlantaDoMercadinhoTeste` (C# puro) calcula as medidas de tudo a partir da largura dos corredores.
- `MontadorDoMercadinhoTeste` (só da Editor) monta a cena a partir da planta. Para testar outra largura de corredor, basta montar de novo com outro valor (de 1,2 a cerca de 2,48 m; ver o README, "Mercadinho de teste").

**Validação:** 509 testes EditMode passando, incluindo os 38 da planta: medidas, as peças novas (geladeiras, bebidas, chiclete e display dos caixas, pães e flores) no lugar, peças sem sobreposição e dentro das paredes, as peças encostadas no vão, o fundo com uma só entrada e o Bote do corredor central passando por ela, o percurso dos carrinhos sem bater nem cair no vão, o início, o café e as paredes chanfradas, em corredores de 1,8, 2,1 e 2,4 m.

Em Play Mode, pela CLI, sem erros no Console:
- os 6 carrinhos andam;
- com o Carniça no tamanho 1,17, a colisão andou pelos corredores até um carrinho bloquear o caminho;
- a captura acima é da câmera do jogo.

O jogo com teclado de verdade ainda não foi conferido.

---

## 17. Cores originais da Kenney

**Para quem joga:** o mundo voltou às **cores originais** da Kenney, em todo o jogo. Piso, paredes, prateleiras, carrinhos, comidas e produtos não estão mais em tons pastel.
- O resto do tema não mudou: a **carne** continua escura, o **contorno** continua bordô, e a carne estragada, os cristais de experiência e o anel da investida mantêm as cores.

![O Mercadinho com as cores originais da Kenney: piso cinza-claro, paredes com faixa verde, prateleiras com produtos amarelos e brancos, o Carniça em vermelho-carne escuro, contorno bordô nas comidas e, na HUD, "Comida: 9" e os ícones do Bote e do Faro em cinza](docs/atualizacoes/cores-originais.png)

**Por dentro:**
- Os 230 modelos do Mini Shop e do Food Kit não têm mais o material remapeado no importador. Eles usam o material `colormap` do próprio FBX, com a textura original `Textures/colormap.png` de cada kit. As cenas não mudam.
- Saíram do projeto a ferramenta `GeradorDeTexturasPastel`, a conversão `PaletaPastel`, as texturas e os materiais de `Assets/Materiais/Pastel/` e os valores `ClareamentoDoMundo` e `SaturacaoDoMundo` da `PaletaDoTema`.
- Novos testes `CoresDaKenneyTestes`: falham se algum modelo da Kenney tiver material remapeado ou se o `colormap` não usar a textura original do kit.

**Validação:** 500 testes EditMode passando, incluindo os 4 das cores da Kenney. Os 13 testes da conversão para pastel e da ferramenta saíram junto com elas.

Em Play Mode, pela CLI, no Mercadinho, na Arena e no mapa de teste do Mercadinho: os modelos da Kenney aparecem com as texturas originais, sem material faltando e sem erros novos no Console. A captura acima é da câmera do jogo, no Mercadinho. A comida que aparece durante a partida, o chefe e o jogo com teclado de verdade não foram conferidos.

---

## 18. Ajustes no mapa de teste do Mercadinho

**Para quem joga:** o mapa de teste ganhou prateleiras e geladeiras, e o pulo sobre o vão agora tem um só lugar.
- **Geladeiras** fecham a borda do vão do lado do café. O pulo só dá para fazer por uma **abertura de 2,8 m** entre elas e a ilha de Ofertas, em frente à entrada do açougue. Do lado do café, o Carniça não cai mais no vão: o Bote bate nas geladeiras.
- Uma **prateleira de bebidas** cobre a parede leste, ao lado da última gôndola. O último corredor continua com 2,1 m, e o corredor central ficou com 2,46 m.
- Os **pães** ficam virados para o salão, e as **flores** saíram da entrada.

![O mapa de teste do Mercadinho em Play Mode: geladeiras na borda do vão, do lado do café, com a abertura para o pulo ao lado da ilha de Ofertas, a prateleira de bebidas na parede leste e os pães à esquerda da entrada](docs/atualizacoes/cores-originais-mapa-de-teste.png)

**Por dentro:**
- `PlantaDoMercadinhoTeste` ganhou `PrateleiraDaParede`, `AberturaDoSalao` e a fileira de geladeiras da borda do vão, e perdeu `Flores`. As gôndolas da direita, os caixas e o café foram 0,64 m para oeste. A largura dos corredores agora vai de 1,2 a cerca de 2,35 m.
- No `MontadorDoMercadinhoTeste`, cada fileira de peças recebe o lado para onde olha.

**Validação:** 508 testes EditMode passando, incluindo os 46 da planta. Os novos conferem a abertura única para o pulo, a passagem até ela e a prateleira da parede. A abertura e a prateleira são conferidas com corredores de 1,8, 2,1 e 2,3 m, e a passagem, com 2,1 m.

Em Play Mode, pela CLI, sem erros no Console:
- os 6 carrinhos andam;
- com o Carniça no tamanho 0,5, um Bote para o norte pela abertura, no centro do corredor central, atravessa o vão e para no açougue;
- também no tamanho 0,5, um Bote para o norte a partir do café bate nas geladeiras, e ele não cai;
- a captura acima é da câmera do jogo.

O pulo com o Carniça maior e o jogo com teclado de verdade ainda não foram conferidos.

---

## 19. Mais peças que derrubam itens

**Para quem joga:** o Bote agora derruba itens de mais peças do mercado, e não só das prateleiras. Continua valendo um item por peça, uma vez só, e andar até a peça não derruba nada.
- **Três itens novos:** pão, tomate e picolé. Por enquanto, eles só contam, como a lata e os outros produtos.
- **Mapa de teste:** as verduras derrubam tomate; as pilhas de latas, lata; os pães, pão; os freezers, picolé; e as bebidas e as geladeiras, refrigerante ou garrafa. As gôndolas continuam com o sorteio de antes.
- **Mercadinho:** os 8 freezers do açougue derrubam refrigerante ou garrafa.
- **Lugar livre:** nos dois mapas, o item só cai num lugar livre, nunca no vão, em outra peça ou atrás de uma parede. Se não houver lugar, nada cai e a peça continua disponível.
- **Contagem:** os itens derrubados no açougue do mapa de teste ou atrás da porta fechada não mudam o número de "Comida", nem enquanto caem.

O mapa de teste também mudou:
- Os **pães** ficam encostados na parede diagonal e um no outro. O Carniça não entra mais atrás deles.
- As **verduras** são uma fileira só, na parede oeste, das geladeiras até a parede da frente. O corredor ao lado ficou com 3,7 m, e o carrinho anda no meio dele.

![O mapa de teste do Mercadinho em Play Mode, com itens derrubados no chão: tomate ao lado das verduras, pão perto das bancadas de pães, picolé no açougue, lata ao lado das Ofertas e bebidas perto das geladeiras e das pontas de gôndola](docs/atualizacoes/pecas-que-derrubam-itens.png)

**Por dentro:**
- `PrateleiraSecreta` tem uma lista de produtos própria (vazia, vale a do nível), considera o giro da peça e só usa a peça depois de achar um lugar livre. As regras ficam em `EstadoDaPrateleira` (C# puro).
- `QuedaDoItem` guarda o destino de cada item em queda. O fim antecipado e a HUD contam o item pelo lugar onde ele vai cair.
- Definições `Pao`, `Tomate` e `Picole` e prefabs `Produto_Pao`, `Produto_Tomate` e `Produto_Picole`, com modelos do Food Kit que já estavam no projeto.
- Na planta do mapa de teste, `PecaGirada` descreve as bancadas giradas, `Dividir` separa as fileiras em peças e `AtrasDaPorta` fica fora do fim antecipado. O montador cria uma peça por modelo nas fileiras que derrubam itens.
- Na cena `Mercadinho`, a caixa única do açougue virou 8 peças, uma por freezer, sem mover os modelos. As 30 prateleiras ganharam a lista própria vazia, e continuam com os produtos do nível. O asset de nível `Mercadinho` não muda.

**Validação:** 560 testes EditMode passando, incluindo os 66 da planta. Os 52 novos conferem, entre outras coisas, a ordem e a escolha do lugar livre, as peças giradas, a peça que continua disponível quando não há lugar, a contagem pelo destino da queda, os três itens novos e as medidas novas do mapa de teste.

Em Play Mode, pela CLI, com Botes iniciados por código e o Carniça no tamanho 0,5:
- **Mercadinho:** Botes nos 8 freezers e em 6 prateleiras (uma de cada fileira) derrubaram um item certo cada, e todos foram coletados. Repetir o Bote ou andar até a peça não derrubou nada.
- **Mapa de teste:** 24 Botes em todos os tipos de peça, incluindo pontas de fileira e os pães, deram o mesmo resultado. "Comida" mudou no salão, mas não no açougue nem atrás da porta fechada.
- **Batidas simuladas:** foram feitas em vários pontos em volta de cada peça, e nenhum item foi para o vão. No Mercadinho, as 38 peças podem derrubar item. No mapa de teste, são 77 das 79: nenhuma batida chegou a dois freezers nos cantos do açougue, quase cobertos pelas peças vizinhas. Pelo lado do vão, só os dois freezers mais a oeste derrubam item, e ele cai atrás da porta fechada.
- **Bote pelo lado do vão:** contra um dos freezers do lado leste, não derrubou nada. Depois, uma batida simulada pelo lado do açougue derrubou o picolé.
- **Bote na diagonal:** encostado numa fileira, derrubou itens de 2 a 6 peças.
- **Passagens:** com o Carniça em 1/16, 1/12, 1/6, 1/3 e 0,5, ele não entrou atrás dos pães, entre eles nem no canto das verduras.
- **Pulo:** no tamanho 0,5, o Bote pela abertura atravessou o vão e parou no açougue. Os 6 carrinhos andaram.
- **Visual:** o contorno aparece nos três itens novos, e a captura acima é da câmera do jogo.
- O Console ficou sem erros nem avisos nos testes dos dois mapas. A exceção foi uma primeira tentativa do teste de passagens, em que a forma de reposicionar o Carniça por código gerou erros. Esse teste foi refeito, e os resultados acima são da segunda tentativa.

O pulo com o Carniça maior e o jogo com teclado, mouse e controle de verdade ainda não foram conferidos.

---

## 20. Experiência e ofertas

**Para quem joga:** no Mercadinho e no mapa de teste, cada item derrubado e coletado dá 1 ponto de experiência. A carne estragada e os cristais não dão. Aos 3, 9, 27, 81... pontos, o Carniça sobe de nível, o jogo para e aparecem **3 cartazes de oferta de mercado**. É preciso escolher um, com mouse, teclado ou controle, e o efeito vale na hora. O nível e os pontos aparecem embaixo da tela, e o progresso vale por uma partida.

![A tela de ofertas no Mercadinho: três cartazes de mercado amarelos e vermelhos (Pimenta, Chocolate e Peixe), com o do meio selecionado, e a barra de experiência em 3/9](docs/atualizacoes/escolha-de-item.png)

**As 12 ofertas:**
- **Carne crua:** tamanho +1/6.
- **Pão:** tamanho +1/8.
- **Bacon:** tamanho +1/3, mas velocidade -20%.
- **Coxa:** velocidade +30% por 5 s e depois +0,3 m/s para sempre.
- **Peixe:** velocidade +0,2 m/s e recarga do Bote -0,25 s.
- **Pimenta:** recarga do Bote -0,5 s, até o mínimo de 0,5 s.
- **Chocolate:** distância do Bote +10%.
- **Café:** o Bote ricocheteia em paredes, peças do mercado e carrinhos. O primeiro café dá 1 ricochete, e cada café a mais dobra. Cada ricochete recomeça a distância inteira.
- **Refrigerante:** segurar o botão do Bote carrega, e soltar dispara. Com a carga cheia, em 1 s, ele vai 50% mais longe (67% com dois refrigerantes e 75% com três). Durante a carga, o Carniça só gira. Uma batida cancela a carga.
- **Sorvete:** cria uma barreira de gelo. Cada sorvete dá 1 bloqueio, e volta 1 a cada 20 s. Um bloqueio evita o dano, o tranco e a carne estragada. Enquanto houver um pronto, os carrinhos próximos andam 50% mais devagar. Um anel azul-claro mostra essa distância, que aumenta com mais sorvetes. A pimenta e o peixe também diminuem a recarga da barreira.
- **Rosquinha:** libera o Faro. Só aparece enquanto ele está bloqueado.
- **Queijo:** o Faro puxa comidas e produtos de 0,5 m mais longe. Só aparece com o Faro liberado.

**Também no chão:** o café, o peixe, o pão e o refrigerante têm o mesmo efeito quando são coletados. O café e o peixe valem também na **Arena**, que não tem experiência nem ofertas. O café do chão já dá o primeiro ricochete.

**Pausa:** durante a escolha, tudo para e depois continua, até um Bote sobre o vão. Se a onda for acabar no mesmo instante, a escolha vem antes. Se o Carniça perder, a derrota vem antes.

**Por dentro:**
- Novo sistema `Evolucao` (`Assets/Scripts/Evolucao/`): progresso, sorteio, pausa e escolha. Os pontos de cada item ficam na `DefinicaoCristal`, e cada oferta é um asset `OpcaoDeEvolucao`.
- As ofertas usam os `EfeitoDeCristal`, e os bônus numéricos usam `Atributo` e `Modificador`. Entram efeitos de ricochete, carga, recarga, duração do Bote, alcance do Faro e barreira.
- `GatilhoDaInvestida` decide quando o Bote carrega e dispara. `BarreiraDeGelo` controla os bloqueios e a recarga, e os carrinhos leem a lentidão pela `BarreiraDoJogador`.
- O peixe tem uma definição própria (`Peixe`), em vez de usar a `CristalBase`.
- A tela é feita por código (`PainelDeEscolha`, `CartazDeOferta` e `FaixaDoCartaz`), com cores próprias (`CoresDoCartaz`) e a fonte **Oferta do Dia**. As imagens vêm dos modelos do Food Kit, pelo `GeradorDeIcones`.
- A cena `Arena` não muda. Na `Mercadinho`, entraram os componentes da experiência, da escolha e da barreira. No mapa de teste, o montador os configura.
- **Fonte:** antes de publicar o jogo ou abrir o repositório, ainda é preciso confirmar com o autor se o arquivo pode ser incluído (ver [`CREDITOS.md`](CREDITOS.md)).

**Validação:** 731 testes EditMode passando, 171 deles novos. Eles conferem, entre outras coisas, as metas, o sorteio, quando cada oferta aparece, os efeitos, o ricochete, a carga, a barreira, a pausa, o fim da onda, a derrota, e se os textos dos cartazes cabem e têm todos os caracteres na fonte.

Em Play Mode, pela CLI, com o Carniça posicionado e os Botes iniciados por código (a carga e o teste sobre o vão usaram um controle virtual). Alguns testes desligaram os carrinhos, zeraram a recarga, deram pontos ou aplicaram efeitos por código:
- **Experiência:** no Mercadinho, 3 Botes nos freezers e 3 coletas levaram a 3/9 e abriram 3 ofertas diferentes. No mapa de teste, a carne estragada e o cristal não deram pontos, e 3 coletas abriram a escolha. A barra também foi conferida em 81/243, com pontos dados por código.
- **Ofertas:** os efeitos de Carne crua, Pão, Bacon, Coxa, Peixe, Pimenta, Chocolate, Rosquinha, Queijo e Sorvete foram conferidos com escolhas confirmadas no painel, algumas com as ofertas trocadas por código. Os do Café e do Refrigerante foram conferidos fora do painel. A Rosquinha deixou de estar disponível com o Faro liberado, e o Queijo passou a estar. A Pimenta deixou de estar disponível em 0,5 s.
- **Pausa:** um bônus da Coxa e um item em queda ficaram parados por 7 s reais e depois continuaram. Durante um Bote sobre o vão, uma escolha parou o Bote, o cronômetro, os carrinhos, a recarga e os itens. Depois, ele chegou ao outro lado, sem um segundo Bote.
- **Fim da onda e derrota:** a escolha veio antes do fim da onda, tanto com o último item quanto com o fim do tempo. A derrota no mesmo quadro não abriu o painel, e a derrota com ele aberto o fechou. Depois de recomeçar, voltaram o nível 1, 0/3 e a velocidade normal do jogo.
- **Ricochete:** foram 40 Botes no mapa de teste, com os carrinhos desligados. Nenhum caiu no vão nem subiu em peças. O efeito mais forte, com 16 ricochetes, fez um caminho de até 55,7 m. Alguns itens coletados no caminho aumentaram a velocidade. Cada Bote coletou de 0 a 3 itens que dão pontos.

  | Ricochetes | Itens derrubados por Bote |
  |---|---|
  | 1 ou 2 | 0 a 3 |
  | 4 | 0 a 4 |
  | 8 | 1 a 8 |
  | 16 | 0 a 10 |

- **Carrinhos:** de frente e sem ricochetes, o Carniça levou a batida. Com 1 ricochete, ele voltou sem levar. Depois do Bote, o carrinho bateu normalmente.
- **Carga:** com um Chocolate, o Bote andou 4,81 m sem carga e 7,22 m com a carga cheia. Durante a carga, o Carniça girou sem andar. Uma batida sem bloqueio a cancelou, e a recarga não foi gasta. Soltar o botão durante uma escolha a descartou; segurá-lo até o fim a manteve.
- **Barreira:** o bloqueio evitou o dano e o tranco, e o carrinho continuou empurrando. O carrinho andou a 2 m/s a 2,1 m do Carniça e a 1 m/s a 1,6 m, e voltou a 2 m/s com o bloqueio gasto. O bloqueio voltou depois de 20 s.
- **Arena:** não apareceram a barra nem o painel. A coleta e o Faro funcionaram. O café deu 1 ricochete, e o Bote voltou da mureta. O peixe mudou a velocidade e a recarga.
- **Tela:** os cartazes foram conferidos em 16:9, 16:10 e 4:3, com a escala de cada tela aplicada por código. O direcional e o botão Sul de um controle virtual e um clique simulado escolheram uma oferta. A captura acima é da câmera do jogo.
- O Console ficou sem erros nem avisos nesses testes.

O teclado, o mouse e o controle de verdade, o ritmo das escolhas, o equilíbrio dos itens, o pulo com o Carniça maior e chegar a 27 pontos numa partida normal ainda não foram conferidos.

---

## 21. Novos valores de experiência e preços em reais

**Para quem joga:** no Mercadinho e no mapa de teste, os itens que já ficam no mapa também dão experiência. Cada **cristal** dá **1 ponto**. **Carne crua, coxa, peixe, café e rosquinha** dão **2 pontos** cada, e os **produtos derrubados** passam de 1 para **2**. A carne estragada continua sem dar pontos. A carne do ponto de partida já deixa a barra em 2/3, e dá para subir de nível antes de pegar o café. Os preços dos cartazes agora têm **R$**.

![A tela de ofertas no Mercadinho, com preços em reais: Coxa (selecionada), Sorvete e Bacon, e a barra de experiência em 3/9](docs/atualizacoes/ofertas-em-reais.png)

**Por dentro:**
- *Experiencia* é 1 no cristal (`Experiencia`), 0 na `CarneEstragada` e na `CristalBase` (a definição padrão do prefab base) e 2 nas outras `DefinicaoCristal`.
- O "R$" é um texto fixo do `CartazDeOferta`, no alto, à esquerda do preço. As `OpcaoDeEvolucao` continuam só com o número. A área do preço ficou mais estreita, então alguns preços diminuem um pouco para caber.
- As cenas não mudam. A Arena continua sem experiência nem ofertas.

**Validação:** 734 testes EditMode passando, 3 deles novos: o "R$" não fica sobre o preço, e o preço não fica sobre a unidade; a Rosquinha que completa um nível já sai das ofertas; e o Refrigerante escolhido antes do café não libera o Bote. Os testes da experiência de cada item, da coleta (com pontos que passam da meta) e dos caracteres da fonte foram atualizados.

Em Play Mode, pela CLI, com o Carniça posicionado por código e os carrinhos desligados:
- **Mercadinho:** a carne do início deixou a barra em 2/3. O cristal deu 1 ponto, e coxa, peixe, café, rosquinha e uma garrafa derrubada por um Bote deram 2 cada. As escolhas abriram em 3/9, antes do café, e em 9/27. Numa partida com 1 ponto por item, a carne estragada, derrubada por código, foi coletada e não deu pontos (o valor dela não mudou), e a Rosquinha não apareceu na escolha feita com o Faro liberado.
- **Refrigerante antes do café:** na mesma partida com 1 ponto por item, com um controle virtual, segurar o botão não carregou nem prendeu o Carniça. Depois do café, o Bote carregou normalmente.
- **Mapa de teste:** a carne do início e um cristal levaram a 3/9, e a rosquinha e mais 4 cristais, a 9/27. As duas escolhas abriram. Nesse mapa, os outros itens não foram coletados com os valores novos.
- **Tela:** os 12 cartazes foram conferidos com o "R$" em 16:9. Em 16:10 e 4:3, o "R$" ainda não foi conferido. A captura acima é da câmera do jogo.
- O Console ficou sem erros nem avisos nesses testes.

O ritmo dos níveis com esses pontos e o teclado, o mouse e o controle de verdade ainda não foram conferidos.

---

## 22. O novo Mercadinho é a cena principal

**Para quem joga:** o jogo agora começa no **mapa novo, que passa a se chamar Mercadinho**. O mapa antigo saiu. O Mercadinho tem **3 ondas de 120 s**, como a Arena, e o chefe aparece no fim de cada uma. Coletar tudo não encerra mais a onda, e o contador "Comida" saiu da tela. As ondas 2 e 3 trazem **14 e 22 itens novos**, sempre no salão e longe das peças e do vão. O nível, a experiência e as ofertas continuam de uma onda para a outra, e cada peça ainda derruba só um item na partida inteira. A Arena não muda.

**Fim da onda durante um Bote:** no Mercadinho, se o tempo acabar no meio de um Bote, a onda **espera o Bote terminar**, com o cronômetro em 0:00. Quem atravessa o vão chega ao outro lado antes de o chefe aparecer. Quem termina sobre o vão cai e perde nessa mesma onda. Antes, o Carniça parava sobre o vão e caía quando a onda seguinte começava.

![O Mercadinho na onda 2 de 3, com os itens novos espalhados pelo salão](docs/atualizacoes/mercadinho-tres-ondas.png)

**Por dentro:**
- **Nomes:** `MercadinhoTeste` (a cena e o asset de nível) virou `Mercadinho`, com os mesmos GUIDs. `MontadorDoMercadinhoTeste` e `PlantaDoMercadinhoTeste` viraram `MontadorDoMercadinho` e `PlantaDoMercadinho`. No build, o Mercadinho é a primeira cena, com o GUID do mapa novo, e a Arena, a segunda.
- **Removidos:** a cena, o asset de nível e o visual (`MercadoVisualKenney`) do mapa antigo, e as sobras do modelo da Unity (`SampleScene`, `Readme.asset` e `TutorialInfo`). Os modelos da Kenney continuam no projeto.
- **Montador:** antes, ele copiava o mapa antigo se a cena não existisse. Agora, se faltar a cena, o nível ou a `Partida`, ele avisa e não muda nada. Ele também liga a `Partida` (3 ondas) à cena.
- **Itens novos:** `DefinicaoNivel` tem *Area Dos Itens Novos* e *Folga Dos Itens Novos*. O quadrado usado na Arena, de -8 a 8 m, incluiria pontos atrás da parede do fundo do Mercadinho. Sem área própria no nível, o quadrado continua valendo, com o mesmo resultado para a mesma semente. As áreas onde a carne estragada pode cair não mudaram.
- **Tentativas:** na área do nível, o sorteio tenta 1.000 posições por item, em vez de 100. Com 100, às vezes faltava lugar para um item da onda 3, mesmo com espaço livre.
- **Fim da onda:** a nova `RegraDeQueda.SeguraOFimDaOnda` segura a onda durante um Bote ou com o Carniça sobre o vão, só em níveis com vão. A posição também conta porque, no último quadro do Bote, ele já terminou, mas a queda só é conferida depois. O `CicloDaPartida.Atualizar` ganhou o parâmetro opcional `segurarOFim`, e o fim antecipado segue a mesma regra.
- O fim antecipado e o contador "Comida" continuam no código, desligados. Nenhuma cena usa o `PartidaTutorial`, só testes.

**Validação:** 762 testes EditMode passando, 28 deles novos. Eles conferem a ordem e os GUIDs das cenas no build, o asset de nível igual à planta, as áreas e a folga dos itens novos e o espaço para os itens das ondas 2 e 3 sem coletar nada. Também conferem o fim da onda durante um Bote: a travessia, a queda na mesma onda, o fim antecipado, uma oferta aberta, a derrota durante a espera e a partida sem nível, como na Arena.

Em Play Mode, pela CLI, com o tempo das ondas adiantado, o Carniça posicionado por código e, nas coletas, os carrinhos desligados:
- **Mercadinho:** as 3 ondas, o chefe visível no fim de cada uma, a vitória e o recomeço na onda 1. Vieram 14 itens novos na onda 2 e mais 22 na 3, todos em lugares permitidos. Na onda 3, um cristal, uma carne, uma coxa e um peixe novos foram coletados e deram os pontos certos. Uma oferta aberta segurou o fim da onda 2.
- **Arena:** 14 itens novos na onda 2 e mais 22 na 3, todos dentro do quadrado. A cena não mudou.
- **Alcance:** com a Editor parada e sem os carrinhos, a colisão da cena foi conferida em 12.107 pontos onde um item pode aparecer. Todos estão livres de colisão, e o Carniça alcança todos até o tamanho 1,75. No tamanho 2, 113 ficam fora de alcance.
- Nenhum erro ou aviso do jogo apareceu nesses testes. A captura acima é da câmera do jogo.

O fim da onda durante um Bote também foi testado em Play Mode, pela CLI, a 60 quadros por segundo de jogo. O Bote foi iniciado por código, com os carrinhos desligados e o tempo adiantado:
- **Travessia:** o Carniça chegou ao outro lado, o chefe veio quando o Bote terminou e a onda 2 começou sem queda. Com uma oferta aberta no meio do salto, o Bote continuou depois da escolha, e o resultado foi o mesmo.
- **Bote que termina sobre o vão:** queda e derrota na onda 1, inclusive com o tempo acabando exatamente no último quadro.
- **No salão:** sem Bote, a onda acabou no quadro seguinte. Com um Bote, ela esperou. Com 5 ricochetes liberados, em quatro direções, a espera foi de 0,27 a 1,05 s de jogo. Numa delas, o Bote terminou sobre o vão e o Carniça caiu.
- **Arena:** a onda acabou no quadro seguinte, no meio do Bote, como antes.
- Nenhum erro ou aviso apareceu no Console.

O teclado, o mouse e o controle de verdade, uma partida completa no tempo normal e o equilíbrio das 3 ondas ainda não foram conferidos.

---

## 23. Cartaz de item novo, pausa e cartazes nas paredes

**Para quem joga:** no Mercadinho, o jogo agora explica **cada item novo**. Na primeira coleta de cada tipo na partida, o **cartaz dele aparece à direita**, sem parar o jogo, com uma dica do efeito. Ele fica 5 s, ou 2,5 s se houver outro esperando. **Esc** ou **Start** pausa a onda e mostra o **efeito completo** e **todos os itens obtidos**, do chão e das ofertas, com as quantidades. O mesmo botão volta ao jogo. Um Bote sobre o vão também para e depois continua. A lata, a garrafa, o biscoito, o tomate, o picolé, o cristal e a carne estragada ganharam cartazes, que servem só de aviso e nunca são oferecidos.

As duas paredes do fundo ganharam **7 cartazes de oferta**, só com a faixa, a imagem e o preço. A Arena não muda.

![O cartaz lateral da Coxa, com a dica, e os 7 cartazes nas paredes do Mercadinho](docs/atualizacoes/cartaz-de-item-novo.png)

![A tela de pausa, com 8 itens e o cartaz completo da Coxa](docs/atualizacoes/pausa-com-itens.png)

**Por dentro:**
- **Cartazes:** a `DefinicaoCristal` ganhou `cartaz`, ligado nos 14 itens, e a `OpcaoDeEvolucao`, `dica`. Os 7 cartazes novos são `OpcaoDeEvolucao` sem efeitos e fora da lista de ofertas.
- **Avisos:** `HistoricoDeItens` e `FilaDeAvisos` (C# puro) têm as regras, e o `AvisosDeItens` as liga ao jogo pelos novos eventos `ColetorDoJogador.Coletado` e `EscolhaDeEvolucao.OfertaAplicada`. Um erro em quem escuta vai para o Console e não interrompe a coleta nem a escolha.
- **Pausa:** a `PausaDaPartida` usa a nova ação `Player/Pausar` e a mesma `PausaDoJogo` das ofertas, sem desligar os componentes do jogador. A pausa não abre com uma oferta aberta ou pendente, e nenhuma oferta abre durante a pausa. Ela segura o tempo e o fim da onda, e o botão usado para passar do chefe não pausa a onda seguinte.
- **Bote:** o bloqueio do botão agora é separado por tela (`BloquearEntrada` e `LiberarEntrada`), e uma tela não libera o bloqueio da outra.
- **Interface:** o `CartazDeOferta` tem três modos: oferta, detalhes e aviso. A criação do Canvas, do título e do `EventSystem` virou código comum às telas de ofertas e de pausa.
- **Paredes:** o `CartazDeParede` usa um Canvas no mundo, sem colisão, e lê a imagem e o preço do asset da oferta. O desenho só aparece em Play Mode. As posições ficam na planta, e o montador cria os cartazes. Se faltar uma oferta, a fonte ou a ação de pausa, ele avisa e não muda a cena.
- **Imagens:** são 7 novas, feitas com modelos e prefabs que já estavam no projeto. As 19 agora usam mipmaps.
- **Testes:** o assembly de testes passou a referenciar `Unity.InputSystem`.

**Validação:** 870 testes EditMode passando, 108 deles novos. Eles conferem o histórico, a fila, as medidas, a grade, os dados e os textos dos cartazes (inclusive os caracteres da fonte e se os textos cabem), os eventos, a pausa, a ligação na cena e a posição dos cartazes das paredes, sem colisão e sem sobrepor peças.

Em Play Mode, pela CLI, com os carrinhos desligados e o Carniça posicionado por código. Os itens coletados eram os da cena, menos a carne estragada do teste da pausa, registrada por código. As ofertas foram escolhidas por código, e o Start e o direcional vieram de um controle virtual:
- **Cartaz lateral:** com uma oferta aberta, ele sumiu, e o tempo dele e o da onda pararam. Depois, ele continuou de onde parou. Com outro esperando, ficou 2,5 s; o último ficou 5 s. Um peixe repetido só aumentou a quantidade.
- **Pausa:** o Start abriu a tela no item do cartaz lateral, e o tempo da onda e o do cartaz pararam. O direcional trocou o item. O Start voltou ao jogo, o cartaz lido saiu e o próximo apareceu. O botão do Bote voltou um quadro depois.
- **Bote sobre o vão:** a 60 quadros por segundo de jogo, a pausa segurou o Carniça sobre o vão por 2 s. Depois, o Bote terminou do outro lado, sem queda.
- **Ondas:** com o tempo adiantado, o chefe escondeu o cartaz, e a pausa não abriu. O Start usado para passar do chefe não pausou a onda 2, e o cartaz continuou de onde parou. Uma derrota provocada por código durante a pausa fechou a tela e voltou à velocidade normal. Depois de recomeçar, o histórico só tinha a carne inicial.
- **Arena:** sem cartaz e sem pausa. O Start não fez nada, e a coleta continuou funcionando. A cena não mudou.
- **Tela:** em 1920×1080, dá para ler a faixa, as imagens e os preços das paredes na captura. Nas imagens geradas, o cartaz lateral não cobre o mapa em 16:9 e 16:10. Em 4:3, ele cobre até 54 px do piso (103 px contando a parede). A tela de pausa coube em 16:9 e 16:10, com 8 itens, e em 4:3, com os 19, parte deles adicionada por código.
- Nenhum erro ou aviso apareceu no Console. As capturas acima são da câmera do jogo, em 1920×1080.

Ainda não foram conferidos: o Esc e as outras teclas, o mouse e o controle de verdade, o analógico, o ritmo dos cartazes numa partida normal e uma partida completa no tempo normal.

---

## 24. Câmera que segue o Carniça no Mercadinho

**Para quem joga:** no Mercadinho, a câmera agora fica mais perto e **segue o Carniça**. Ela para perto das paredes, **se afasta quando ele cresce** e, na vez do chefe, **vai até ele** e depois volta. O lado de fora virou um **fundo escuro liso**. Parte dos carrinhos, dos itens e do vão fica fora da tela. A cor do fundo é **provisória**. A Arena não muda.

Os cartazes mantêm o tamanho. Com a câmera mais perto, os das paredes aparecem maiores, e o lateral cobre parte do mapa. Na captura com o Carniça no fundo do mercado, os da parede norte ficaram cortados no alto da tela, só com o preço à vista.

![O começo da partida com a câmera mais perto: o Carniça entre os balcões de ofertas e o cartaz lateral da Carne crua por cima do mapa](docs/atualizacoes/camera-inicio.png)

![O Carniça no tamanho 1, com a câmera mais longe, e o fundo escuro fora das paredes](docs/atualizacoes/camera-tamanho-1.png)

![Na vez do chefe da onda 1, a câmera está nele, e o texto do meio da tela passa por cima dele](docs/atualizacoes/camera-no-chefe.png)

**Por dentro:**
- **Contas:** novo sistema `Enquadramento`, em C# puro, sem Cinemachine. `EnquadramentoDaCamera` calcula quanto do chão aparece em cada linha da tela. A ordem de prioridade é: manter o Carniça na área segura, mostrar o mínimo do lado de fora e deixar o Carniça no centro. `ZoomDaCamera` calcula a distância, e `SeguidorDaCamera`, o movimento.
- **Cena:** `CameraDoJogador` fica na `Main Camera` do Mercadinho e roda no `LateUpdate`, com o tempo do jogo. Os valores ficam em `Assets/Dados/Camera/Mercadinho`.
- **Limites:** a planta calcula os limites, com as paredes, e o montador os grava no novo campo `limitesDaCamera` do asset de nível. Sem o asset da câmera, o montador avisa e não muda nada. Com valores inválidos, ele para com um erro antes de mudar a cena. Na cena, só a `Main Camera` mudou.
- **Chefe:** a `ApresentacaoDoChefe` agora dá acesso ao objeto do chefe, só para leitura.

**Validação:** 965 testes EditMode passando, 95 deles novos. Eles conferem:
- o chão visível, comparado com a projeção de uma `Camera` da Unity;
- o Carniça na área segura numa grade de pontos por todo o piso, em 16:9, 16:10 e 4:3 e com seis distâncias, sem saltos da câmera;
- os limites, o zoom, a suavidade em taxas de quadros diferentes e um ponto na velocidade de um Bote;
- a ida até o chefe e a volta, a vitória, a derrota, a queda no vão e a pausa;
- os valores inválidos, as peças que faltam e a ligação nas duas cenas.

Em Play Mode, pela CLI, com os carrinhos desligados, um controle virtual e o Carniça posicionado por código em parte dos testes. O Bote, a pausa, as escolhas de ofertas, a passagem do chefe e a derrota foram iniciados por código, e o tempo da onda foi adiantado:
- **Área segura:** em todos os quadros conferidos, o Carniça ficou na área segura: andando, em 6 pontos junto das bordas e num Bote sobre o vão. Na queda, a câmera não desceu.
- **Zoom:** a câmera foi de 8,2 m (tamanho 0,5) para 9,7 m nos tamanhos 1 e 2 e voltou a 7,8 m nos tamanhos 1/3 e 0,1.
- **Pausa e oferta:** a câmera parou durante 1,5 s reais e depois continuou.
- **Chefe:** nas 3 ondas, a câmera foi até ele em 0,59 s, ficou lá e voltou em 0,58 a 0,59 s. Na vitória, voltou para o Carniça; na derrota, continuou nele. Depois de cada recomeço, o Carniça e a câmera estavam no começo da partida.
- **Interface:** a posição do cronômetro na tela variou só cerca de 0,00001 da largura ou da altura. Nas capturas, a HUD e o cartaz lateral ficaram na frente dos cartazes das paredes. No nordeste, o cronômetro ficou por cima de um cartaz e difícil de ler.
- **Lado de fora:** medido nas imagens em 16:9, sem a interface. Com a distância inicial, o fundo ocupou 1,7% da tela no ponto de partida, 1,9% no nordeste, 2,1% no fundo e 15,8% no pior ponto, na entrada chanfrada. No tamanho 1, no ponto de partida, ocupou 2,6%. Nos piores pontos dos outros formatos, foram 15,7% em 16:10 e 16,8% em 4:3. O pior ponto de cada formato veio de uma simulação só com o piso, sem as paredes, nos lugares onde o Carniça cabe.
- **Arena:** o Carniça andou, e a câmera continuou parada, com a mesma posição, lente e céu. A cena não mudou.
- Nenhum erro ou aviso apareceu no Console. As capturas acima são da câmera do jogo, em 1920×1080, com os carrinhos ligados e o tamanho do Carniça ajustado por código. Na primeira, ele está com 1/3, mas no jogo a carne do ponto de partida já o faz crescer para 0,5.

Com a câmera mais perto, aparecem duas falhas que a cena já tinha: as bordas do vão têm riscos, e o piso junto das paredes chanfradas tem buracos e pontas para fora. Elas não foram corrigidas.

Ainda não foram conferidos: o movimento da câmera com o teclado e o controle de verdade, o ritmo e a dificuldade com parte do mapa fora da tela e uma partida completa no tempo normal.

---

## 25. Cartazes menores e paredes nas bordas do vão

**Para quem joga:** os cartazes ficaram **bem menores** e cobrem menos a tela. O cartaz lateral tem o mesmo tamanho em qualquer tela, com letras maiores em relação a ele. Os das paredes ficam em pé e encostados nelas. Agora são **10** (antes, 7), nas paredes norte e leste do fundo e na nordeste, e um deles está torto. As paredes novas do vão não têm cartazes.

As bordas do vão ganharam **paredes**, abertas só no lugar do pulo. A abertura, a entrada do fundo e a largura do vão não mudam. Um Bote reto passa igual, mas **um Bote na diagonal pode bater nas paredes**. Os freezers da borda foram para trás delas, e a passagem do fundo ficou mais estreita.

Um Carniça grande **não sobe mais nas paredes e nas peças**. A Arena não muda.

![O começo da partida: o cartaz lateral pequeno no canto direito, as paredes novas nas bordas do vão, sem cartazes, e dois cartazes da parede nordeste, parte deles atrás do lateral](docs/atualizacoes/cartazes-menores.png)

![As paredes nas bordas do vão, com colunas nas pontas: a abertura do salão, em frente ao Carniça, e a entrada do fundo. À direita, os cartazes da parede nordeste](docs/atualizacoes/paredes-do-vao.png)

![O fundo do Mercadinho: cinco cartazes na parede norte, o primeiro torto, um menor acima dos freezers da parede leste e, à direita, os da nordeste. As paredes do vão não têm cartazes](docs/atualizacoes/cartazes-do-fundo.png)

**Por dentro:**
- **Cartaz lateral:** 164 × 282 numa tela de 1080 de altura (antes, até 349 × 598). Ele é montado já nesse tamanho, com organização própria: a dica tem letras de pelo menos 18, em até 4 linhas, e o lembrete, de 15, em uma linha. A conta que dependia da largura da tela saiu. Os cartazes das telas de ofertas e de pausa não mudam.
- **Cartazes das paredes:** 10, com 0,56 × 1,03 m (antes, 7 com 1,3 × 2,4 m): 5 na parede norte do fundo, 1 na leste e 4 na nordeste. O novo `LugarDoCartaz`, em C# puro, descreve o lugar, o lado, a inclinação e a escala de cada um. O torto sobe para não entrar no chão, e o da parede leste diminui para caber acima dos freezers.
- **Paredes:** `PlantaDoMercadinho.ParedesDoVao` tem 4 paredes de 0,6 m de espessura, com colunas nas pontas livres. As do sul ficam sobre o vão, com uma base escura até o fundo dele. A colisão tem o comprimento exato, para não estreitar as aberturas.
- **Freezers:** foram 0,6 m para trás, e a passagem entre eles e as geladeiras do fundo caiu de 2,63 para 2,03 m. O balcão a leste da entrada perdeu o freezer do canto, que não tinha posição conhecida de onde um Bote o alcançasse. São 15 freezers (antes, 16) e **78 peças que derrubam itens** (antes, 79). O primeiro freezer da parede leste (`Acougue_3_Peca_1`) ficou quase todo atrás do outro balcão e quase sempre fora de alcance.
- **Colisões mais altas:** as das paredes e das peças sólidas agora têm 6 m. Com cerca de 1 m, um Carniça a partir do tamanho 1,25, mais ou menos, subia ao encostar nelas e, sem gravidade, continuava no alto. Essa falha já existia, mas, com a passagem mais estreita, um Carniça no tamanho 2 subia nos freezers e saía do mapa. A aparência e a base das colisões não mudam. `PrateleiraSecreta` ganhou o campo *Altura Da Peca*, para os itens saírem da mesma altura de antes.
- **Limite de tamanho:** com a passagem de 2,03 m, um Carniça maior que ela não vai para os lados do fundo. Antes, o tamanho 2,25 passava.
- **Cena:** na primeira montagem, só mudaram as paredes novas com as colunas, as colisões e as bases delas, os freezers, os cartazes e as listas de filhos dos objetos que os contêm. No asset de nível, só os dois balcões de freezers do vão mudaram. Na segunda, para as colisões, só mudaram o tamanho e o centro de 100 caixas e a *Altura Da Peca* de 78 peças. Depois dela, só os cartazes mudaram. A terceira montagem tinha só 4, todos nas paredes do vão. A quarta, que é a atual, só difere da segunda porque não tem esses 4 cartazes, o que também muda a lista de filhos do objeto que contém os cartazes. O asset de nível é o mesmo desde a primeira.

**Validação:** 1011 testes EditMode passando (eram 965). Os novos conferem:
- o cartaz lateral no canto e acima da HUD em várias larguras de tela, e as 14 dicas e o lembrete com as letras mínimas;
- os cartazes na frente da parede certa, sem sobrepor peças, colunas ou outros cartazes, e nenhum nas paredes do vão;
- o cartaz torto acima do chão, o da parede leste entre os freezers e o topo da parede e os valores inválidos;
- as paredes, as colunas e as aberturas com corredores de 1,8, 2,1 e 2,3 m, e a passagem do fundo;
- na cena, as paredes iguais à planta, as colisões altas e a altura de onde os itens saem.

Em Play Mode, pela CLI, com um controle virtual e o Carniça posicionado por código. Nos testes de movimento, os carrinhos e a conferência da queda ficaram desligados, e as quedas foram contadas aplicando a `RegraDeQueda` ao ponto final de cada Bote. A queda de verdade só foi testada andando pela abertura. Nos testes com muitos Botes, as ofertas também ficaram desligadas, e os itens que já estavam na cena, escondidos. Nos da interface, as coletas, as escolhas de ofertas, o fim da onda e a derrota foram iniciados por código. Para comparar, as paredes novas foram desligadas e os freezers da borda voltaram ao lugar antigo, só na memória.

Os testes abaixo já tinham as colisões mais altas e são da segunda montagem. Na terceira, o teste das paredes foi refeito, e 7 tamanhos pequenos foram testados. **Nenhum deles foi repetido na montagem atual**, que só difere dessas duas nos cartazes, sem colisão. Nela, rodaram os testes EditMode e foram feitas as capturas:
- **Subida:** nenhuma, em 10 tamanhos de 0,5 a 2,5, com Botes retos e na diagonal contra paredes antigas e novas, geladeiras, freezers e quinas da entrada. Também nenhuma em 7 tamanhos de 1 a 2, andando contra a parede sul e com 6 Botes seguidos nela e na parede nova a oeste da entrada.
- **Pulo reto:** nos tamanhos 0,33, 0,5, 1, 1,5 e 2, em vários pontos da abertura e na velocidade base, os resultados e os pontos finais da ida e da volta foram iguais com e sem as paredes. Todos os Botes de volta passaram. Na ida, as falhas também acontecem sem as paredes.
- **Pulo na diagonal:** 24 comparações de 10 Botes, a 10, 20 e 30°, nos tamanhos 0,5 e 1, sem ricochete e com 1. Só uma piorou: com 1 ricochete, no tamanho 1, a volta a 20° foi de 1 queda para 2. Várias melhoraram.
- **Paredes:** em nenhum quadro o Carniça ficou dentro de uma parede nova, em Botes nos tamanhos 0,1, 0,5, 1 e 2, sem ricochete e com 1, e andando na entrada em 0,1, 0,5, 1 e 1,5. Alguns Botes na diagonal perto das pontas contornaram a parede pela abertura ou pela entrada.
- **Passagem do fundo:** do tamanho 1 ao 2, o Carniça andou para os dois lados. Em 2,1, 2,25, 2,4 e 3, não foi para os lados e continuou dentro do mapa. Em 2,4 e 3, ele foi colocado por código na entrada, onde não cabe.
- **Itens:** em 9 tipos de peça, os itens saíram de 1,00 a 1,70 m, subiram até 1,21 a 1,72 m e pararam a 0,8 m. Os 11 itens do fundo foram coletados, inclusive a rosquinha.
- **Freezers:** no tamanho 1, 13 dos 15 derrubaram itens, e os 227 itens caíram em lugares bons. O `Acougue_3_Peca_4` já estava fora de alcance. O `Acougue_3_Peca_1` derrubou itens em 5 tamanhos de 0,1667 a 0,4167, mas em nenhum dos 45 Botes de cada tamanho em 0,5, 0,6667 e 1.
- **Queda:** andando pela abertura, o Carniça caiu e perdeu, e o recomeço funcionou.
- **Interface e Arena:** os cartazes laterais entraram na fila, trocaram e saíram, e a pausa, as ofertas, a passagem do chefe, a derrota e o recomeço funcionaram como antes. A Arena não tem cartazes nem pausa, e a cena dela não mudou.
- **Tamanhos pequenos:** na terceira montagem, o Carniça andou os mesmos 2,33 m em 40 quadros nos 7 tamanhos testados, de 0,0833 a 0,3333. Em outro teste, na segunda, batidas de carrinhos o levaram a 0,0833 e a 0,125. Nos dois, ele continuou andando, inclusive depois da pausa e da passagem do chefe, e deu o Bote. Os itens e o Carniça foram posicionados por código, com as ofertas desligadas. Também na segunda montagem do Mercadinho, e na Arena, em 10 tamanhos de 0,0625 a 1 definidos por código, ele também andou, deu o Bote e ricocheteou numa parede, sem erros ou avisos.
- Nenhum erro ou aviso apareceu no Console nos testes feitos na terceira montagem, nem nas capturas da atual.

**Ao testar por código**, não desligue e religue o `CharacterController` para mudar o Carniça de lugar. Abaixo do tamanho 0,15, a Unity não recria a cápsula, porque o *Step Offset* (0,3) passa da altura dela: o Carniça para de andar, e o Console mostra erros. Isso aconteceu com uma versão anterior dos roteiros de teste, e os resultados abaixo de 0,15 foram refeitos. Mude a posição e chame `Physics.SyncTransforms()`. O jogo não faz esse religamento.

Só antes das colisões mais altas, os freezers foram testados nos tamanhos 0,17, 0,33 e 0,5. Em todos, os itens caíram em lugares bons.

As capturas acima são da câmera do jogo, em 1920×1080, com a posição e o tamanho (0,5) do Carniça ajustados por código. Elas são da montagem atual, e o cartaz lateral também foi conferido nela em 16:10 e 4:3. Nas capturas, o cronômetro não cobre nenhum cartaz das paredes. No começo da partida, o cartaz lateral cobre parte dos cartazes da parede nordeste em 16:9 e 16:10. Em 4:3, não cobre nenhum.

Os riscos nas bordas do vão, uma falha que já existia, continuam.

Ainda não foram conferidos: o pulo, os Botes na diagonal, o fundo mais estreito e os tamanhos pequenos com o teclado e o controle de verdade, a escolha de ofertas com o Carniça pequeno, a leitura dos cartazes durante o jogo e uma partida completa no tempo normal.

---

## 26. Mercadinho sem vão, com três áreas novas

**Para quem joga:** o **vão virou piso**, e não há mais como cair no Mercadinho. Agora **só se perde ficando pequeno demais**. Quando o tempo acaba, a onda termina **na hora, mesmo durante um Bote**, como na Arena.

O fundo tem **duas entradas**, pelo meio e pela nova **área dos funcionários**, onde fica o **café**. A nordeste ficam o **banheiro** e a **limpeza**. Os móveis têm colisão, mas não derrubam itens. Das 6 geladeiras que ficavam na borda do vão, 4 formam uma **ilha** e 2 ficam na parede ao lado da entrada do meio. Continuam 78 peças que derrubam itens.

A rosquinha e os 10 cristais continuam no fundo, agora **ao alcance de quem anda**. Nas ondas 2 e 3, os itens novos também podem aparecer no piso novo, mas não no fundo nem nas três áreas.

Os **10 cartazes** das paredes ficaram menores e **todos tortos**, com alturas, tamanhos e espaços diferentes, e nenhum toca o chão. São duas duplas e 6 separados, sempre nos mesmos lugares. A Arena não muda.

![O começo da partida: o piso novo ao norte das Ofertas, o café na área dos funcionários, os cartazes tortos e o cartaz lateral](docs/atualizacoes/inicio-piso-novo.png)

![O Carniça ao sul da ilha de 4 geladeiras. Ao norte dela, as 2 geladeiras da parede, uma dupla de cartazes e as portas do banheiro e da limpeza](docs/atualizacoes/ilha-de-geladeiras.png)

![O Carniça no banheiro, com dois vasos, uma pia com espelho e uma lixeira. À direita, a limpeza, com a lavadora, a secadora e a estante](docs/atualizacoes/salas-novas.png)

![O Carniça no fundo, com cinco cartazes tortos na parede norte. Embaixo, à esquerda, o café na área dos funcionários](docs/atualizacoes/fundo-aberto.png)

**Por dentro:**
- **Planta:** `PlantaDoMercadinho` agora descreve o fundo, as três áreas, as portas, as 6 paredes internas, com 8 colunas, contando a da parede da porta fechada, e os móveis. `Enfileirar` distribui os móveis por igual numa parede. O vão, as paredes dele e as contas do pulo saíram da planta. Os limites da câmera são os mesmos.
- **Montador:** monta as paredes internas nos dois sentidos, com a colisão no comprimento exato, e os móveis em `Nivel/Moveis`. Cada modelo é alinhado pelas malhas dele. Se faltar o modelo de algum móvel, ele para antes de mudar a cena. O fosso antigo sai da cena na montagem.
- **Modelos:** 10 do Furniture Kit 2.0, da Kenney (CC0), só com cores nos materiais, sem textura, e 2 do Mini Shop.
- **Cartazes:** tamanho base de 0,45 × 0,83 m (antes, 0,56 × 1,03 m). `LugarDoCartaz` ganhou a camada, para o segundo cartaz de uma dupla ficar na frente do primeiro. `EscalaEntre` agora considera a inclinação. A distância da parede passou de 6 para 8 cm, para os cartazes não entrarem nas colunas.
- **Regra da queda:** ela e a espera do fim da onda continuam no projeto, para outros mapas, mas hoje nenhum nível tem vão. Os testes da espera usam um nível com vão criado só na memória. O material `Vao` continua, sem uso.
- **Cena e nível:** na cena, só mudaram o vão, as paredes, o piso, as colunas, as geladeiras, os móveis, o café, os cartazes e as ligações entre esses objetos. No nível, saíram o vão e as áreas fora do fim antecipado, e mudaram as áreas com e sem itens novos.

**Validação:** 1036 testes EditMode passando (eram 1011). Os novos e os ajustados conferem:
- a planta, o nível e a cena sem vão, e o piso em toda a área interna;
- as áreas, as portas, as paredes, a ilha e os móveis, sem sobreposição, com corredores de 1,8, 2,1 e 2,3 m;
- o caminho do início até cada área, a volta pelas duas entradas do fundo e a volta na ilha;
- as 15 geladeiras, as 78 peças, o café na área dos funcionários e os itens novos só onde podem aparecer;
- os modelos dos móveis dentro da colisão deles, vistos de cima;
- o fim da onda na hora no Mercadinho, e a espera e a queda num nível com vão;
- os 10 cartazes tortos, com as folgas do chão e do topo e na frente da parede certa. Só as duas duplas se sobrepõem, sem cobrir o preço nem a imagem do cartaz de trás.

Em Play Mode, pela CLI, com um controle virtual e o Carniça posicionado por código em parte dos testes. Os carrinhos ficaram desligados em quase todos os testes, menos no do percurso deles. Nos de passagem e de Bote, as ofertas também ficaram desligadas, e os itens que já estavam na cena, escondidos. A conferência da queda ficou desligada só nas passagens e nos Botes contra paredes, móveis e geladeiras. O fim das ondas, a experiência da oferta, a escolha das ofertas, as batidas e o recomeço foram feitos por código:
- **Piso novo:** 1.608 Botes nos tamanhos 1/3, 1 e 1,5, com 0, 1 e 3 ricochetes, sem queda e sem sair do mapa. Desses, 964 terminaram no piso novo. Andando pelo piso novo, no tamanho 1, o Carniça também não caiu.
- **Volta pelas duas entradas do fundo:** completa nos dois sentidos em 7 tamanhos, de 1/3 a 2. Em 2,1, ele parou entre os freezers e as geladeiras.
- **Volta na ilha:** completa nos dois sentidos em 5 tamanhos, de 1/3 a 1,7. **Em 1,8, 2 e 2,1, ele não passou ao sul da ilha**, onde há 1,73 m até as gôndolas. Essa medida é a mesma de antes.
- **Banheiro e limpeza:** entrou e saiu em 9 tamanhos, de 1/3 a 2,05. **Em 2,1, entrou no banheiro, mas não conseguiu sair**, e não entrou na limpeza. De 2,2 a 2,4, não entrou em nenhum dos dois.
- **Outras passagens:** pelo meio do fundo, entrou e saiu até 2,1. Em 2,2 e 2,3, entrou, mas parou antes do ponto final, e a saída não foi testada. Em 2,4, não entrou. Foi até perto do café e voltou, pelo salão e pelo fundo, até 2,2. Em 2,3 e 2,4, não chegou ao ponto final, e a saída também não foi testada.
- **Paredes, móveis e geladeiras:** 2.202 Botes nos tamanhos 0,1, 0,5, 1, 1,5 e 2, sem ricochete e com 1, e 224 testes andando, nos tamanhos 1/6, 0,5, 1 e 1,5, contra as 7 paredes de dentro, os 11 móveis, a ilha e as 2 geladeiras da parede. Em nenhum deles o Carniça ficou dentro de um desses obstáculos ou saiu do mapa. A altura mudou no máximo 9 mm, no tamanho 0,1. No tamanho 0,1, os Botes partiram de perto de todos os 20 obstáculos. Nos outros, o Carniça não cabia ao lado de alguns: foram 19 em 0,5, 18 em 1, 16 em 1,5 e 11 em 2.
- **Itens das geladeiras:** as 6 derrubaram itens nos tamanhos 0,5, 1 e 1,5, em todos os Botes feitos dos lados onde o Carniça cabia. Os 160 itens pararam fora das paredes, das peças e dos móveis.
- **Coleta:** andando do piso novo, o Carniça pegou o café, a rosquinha e os 10 cristais do fundo e voltou pelo meio. Duas ofertas apareceram e foram escolhidas por código.
- **Ondas:** as 3 acabaram no quadro seguinte ao fim do tempo, no meio de um Bote sobre o piso novo, sem queda. O chefe apareceu nas 3, e a última levou à vitória. Entraram 14 itens novos na onda 2. Na onda 3, os 36 das duas ondas continuavam em lugares permitidos, 8 deles no piso novo.
- **Carrinhos, pausa, oferta e derrota:** os 6 carrinhos fizeram o percurso, e a pausa e a oferta abriram e fecharam. Na terceira batida simulada, o Carniça ficou pequeno demais e perdeu. O recomeço funcionou.
- **Arena:** o Carniça andou, e a onda acabou durante um Bote, como antes. A cena não mudou.
- Nenhum erro ou aviso apareceu no Console.

As capturas acima são da câmera do jogo, em 1920×1080, com a posição e o tamanho (0,5) do Carniça ajustados por código. O começo da partida também foi conferido em 16:10 e 4:3. Nas capturas:
- **Cartazes:** as letras ficam um pouco serrilhadas, mas dá para ler os preços. No começo da partida, o cronômetro cobre parte do cartaz do Pão em 16:9 e 4:3, encosta nele em 16:10 e, em 4:3, também cobre parte do cartaz do Peixe. O cartaz lateral cobre parte da dupla da parede nordeste em 16:10. Quando a câmera está mais a oeste, a geladeira ao lado esconde parte do primeiro cartaz dessa dupla.
- **Móveis:** o espelho passa do topo da parede, e o carrinho de carga fica quase todo escondido pela estante.
- **Riscos na borda do vão:** não aparecem mais.

Os buracos e as pontas do piso junto das paredes chanfradas, uma falha que já existia, não foram corrigidos.

Ainda não foram conferidos: o mapa com o teclado e o controle de verdade, o tamanho das salas e a leitura dos cartazes durante o jogo, o ritmo dos níveis com a recompensa do fundo mais fácil de alcançar e uma partida completa no tempo normal.

---

## 27. Correções na pausa

**Para quem joga:** ao abrir a pausa com o **mouse parado em cima da grade**, ela continua no item do cartaz lateral ou, sem ele, no último obtido. Antes, isso podia trocar o item ao reabrir a pausa. Quando o mouse se mexe, ele volta a trocar o item, e o clique sempre funciona.

**Por dentro:**
- **Mouse:** a Unity avisa que o mouse entrou numa célula mesmo quando ela aparece embaixo dele. `PonteiroParado` compara a posição do mouse com a da abertura, e a `CelulaDeItem` passa a avisar quando o mouse entra e se move. Se ele já estava em cima da célula, o primeiro movimento também vale.
- **Fechamento:** a `PausaDaPartida` agora volta o jogo antes de esconder a tela e confere se a tela existe. Antes, se ela fosse destruída com a pausa aberta, o jogo continuava parado, e o Bote, bloqueado. Nenhum jeito de isso acontecer numa partida normal foi encontrado.
- **Documentação:** o README agora diz o que o `MontadorDoMercadinho` confere antes de mudar a cena e o que pode acontecer se faltar outra coisa. O comentário de `DerrubarCarneEstragada` explica que as áreas sem itens novos também podem estar ao alcance de quem anda.

**Validação:** 1047 testes EditMode passando (eram 1036). Os novos conferem:
- a comparação das posições, inclusive sem mouse e ao abrir de novo;
- o mouse parado na grade em duas aberturas seguidas, o primeiro movimento, a entrada em outra célula, o clique e a seleção;
- o fechamento e o desligamento da pausa com a tela destruída.

Em Play Mode, pela CLI, com um mouse e um controle virtuais, os carrinhos desligados e os itens registrados por código. O mesmo roteiro, com 11 conferências, rodou antes e depois das correções:
- **Antes:** 2 falharam. Ao reabrir a pausa com o mouse parado em cima de outra célula, o item trocou. Com a tela destruída, a pausa não fechou. Na primeira abertura, o mouse parado já não trocava o item.
- **Depois:** as 11 passaram: o mouse parado na primeira abertura e ao reabrir, o primeiro movimento na mesma célula e o movimento para outra, o direcional com o mouse parado, o mouse se mexendo dentro de uma célula depois do direcional (sem trocar o item), o clique sem mexer o mouse, a abertura com o mouse fora da grade e a entrada dele nela, o fechamento normal e o fechamento com a tela destruída. Nenhum erro ou aviso apareceu no Console.

Ainda não foi conferido com o mouse, o teclado e o controle de verdade.

---

## 28. Carrinhos que viram

**Para quem joga:** o Carniça não sobe mais nos carrinhos. Se um carrinho empurrar o Carniça contra algo e ele não tiver para onde ir, o carrinho **volta na hora**, pelo mesmo caminho, e depois segue o vai e vem normal. A batida continua valendo. Antes, um Carniça grande podia subir no carrinho e continuar no alto. No fim norte dos corredores do hortifrúti e da esquerda, o carrinho também podia empurrá-lo para dentro do balcão das Ofertas.

**Por dentro:**
- **Altura:** a colisão dos carrinhos passou de 0,773 m para 6 m, como a das paredes e peças. O desenho, a base e o percurso não mudam.
- **Espaço:** só aumentar a altura piorava o aperto contra as Ofertas. Perto do carrinho, o `CharacterController` se afasta até uma pele (0,08 m) de distância sem conferir o que há atrás. Por isso, conferir a sobreposição depois do empurrão não bastava. Agora, o carrinho mede com um `CapsuleCast` o espaço livre depois do personagem. Se não couberem uma pele de cada lado e uma folga de 0,01 m, ele dá a batida, não anda nesse quadro e vira (`Empurrao.SemSaida`).
- **Quando não vira:** o personagem está atrás, ao lado ou só raspando no canto do carrinho, ou pode deslizar numa superfície inclinada.
- **Volta:** `VaiEVem.TempoDaVolta` troca o tempo do carrinho pelo do mesmo lugar no outro sentido. Assim, ele não pula de posição. Depois de uma virada, os carrinhos deixam de seguir o ritmo original entre eles.

**Validação:** 1086 testes EditMode passando (eram 1047). Os novos e os ajustados conferem:
- a falta de espaço na frente, atrás, ao lado e no canto, com o carrinho indo e voltando, e valores inválidos;
- a virada em vários momentos do ciclo, sem mudar o lugar nem a velocidade, e a volta até as duas pontas;
- o carrinho com o personagem contra uma parede, em tamanhos de 0,33 a 2, com dano, com a batida bloqueada e depois de um ricochete: ele vira, e sempre cabe uma pele de cada lado. Também conferem o empurrão com espaço livre e a medida com paredes retas e inclinadas;
- a altura da colisão das paredes, das peças e dos 6 carrinhos na cena.

O empurrão do `CharacterController` para dentro de uma parede não aconteceu nos testes EditMode. Por isso, eles conferem o espaço, e o resultado foi conferido em Play Mode.

Em Play Mode, pela CLI, com um controle virtual. Posições, tamanhos e o momento do ciclo dos carrinhos foram definidos por código, com as ofertas desligadas e os itens escondidos. Os casos são os do roteiro, não a chance de algo acontecer numa partida:
- **Aperto contra as Ofertas:** 326 casos nas pontas norte do hortifrúti e da esquerda, de 0,33 a 2, a 60 quadros por segundo. Metade começou com 60 s de invulnerabilidade. Com a colisão antiga, houve 138 subidas, e ele entrou no balcão em muitos casos. Depois, nenhuma subida nem sobreposição com o balcão, e o carrinho virou em todos os casos.
- **As duas pontas dos 6 corredores:** 552 casos, de 0,33 a 2, a 60 quadros por segundo, com metade também invulnerável. Nenhuma subida nem sobreposição com os carrinhos ou com os obstáculos medidos pela planta. Essa medida não inclui as bancadas de pães. Os 306 casos das pontas sul rodaram de novo, com uma medida das colisões da cena que inclui as bancadas, e não houve sobreposição. Quatro viradas marcadas como sem obstáculo eram diante de uma bancada de pães.
- **Regras do jogo:** nos corredores do hortifrúti, central e Direita2, de 0,67 a 2, parado, andando e com Botes, com e sem ricochetes: 880 casos a 60 quadros por segundo e 878 a 30. Com a colisão antiga, do tamanho 0,83 ao 2, houve 137 subidas em 664 casos a 60 e 115 em 662 a 30. Depois, nenhuma, nem viradas sem obstáculo por perto. A 60 quadros por segundo, a medida das colisões da cena também não encontrou sobreposição. A 30, só foi usada a medida pela planta.

Nesses testes, nenhum erro ou aviso apareceu no Console. Alguns casos dos tamanhos grandes não tinham lugar para o Carniça e não foram testados. Ainda não foi conferido com o teclado e o controle de verdade, nem numa partida inteira.

---

## 29. Bote que causa dano em inimigos

**Para quem joga:** o Bote já pode causar dano e derrotar inimigos, mas **ainda não há inimigos nas cenas**, então nada muda nas partidas por enquanto. Quando houver:
- **Dano:** cresce com o tamanho do Carniça e com a velocidade de movimento no início do Bote. No tamanho e na velocidade iniciais, sem carga, é 1. A carga do Refrigerante aumenta o dano pelo mesmo bônus da distância: até 50%, 67% e 75% com um, dois e três.
- **Se o acerto mata:** o Bote atravessa o inimigo, sem se desviar nem perder distância, e pode derrotar vários no caminho.
- **Se o inimigo sobrevive:** o Bote gasta um ricochete, muda de direção e recomeça a distância, como numa parede. Sem ricochetes, o acerto vale, e o Bote para no inimigo ou desliza por ele. Acertar de raspão também causa dano.
- **Limite:** cada ricochete libera mais um acerto no mesmo inimigo. Com N ricochetes, são até N + 1 acertos em cada um. Sem acerto liberado, o inimigo vale como uma parede.

Ainda não há efeito visual nem som para o dano.

**Por dentro:**
- **Vida:** `Vida` guarda as regras, e `VidaDoInimigo` as liga a um objeto e avisa o dano e a morte. A mesma base serve para inimigos comuns e chefes.
- **Dano:** `ParametrosDeDanoDaInvestida` faz a conta, com as referências no `DefinicaoInvestida`. A distância e o dano usam o mesmo bônus de carga (`GatilhoDaInvestida.Bonus`).
- **Acertos:** `AcertosDaInvestida` decide se o Bote atravessa, ricocheteia, é segurado pelo inimigo ou ignora o contato. O `InvestidaDoJogador` trata os contatos na ordem em que acontecem.
- **Travessia:** com a morte, o personagem deixa de colidir com o inimigo (`Physics.IgnoreCollision`), volta ao começo do passo e o repete.
- **Batidas em prateleiras:** o passo descartado poderia deslizar até uma prateleira e derrubar um item. Agora, o `ImpactoDaInvestida` usa o aviso `InvestidaDoJogador.Bateu`, que só inclui as batidas do passo que vale.
- **Inimigos que andam até o personagem:** os scripts deles podem usar `InvestidaDoJogador.TocarInimigo`, com as mesmas regras.

**Validação:** 1309 testes EditMode passando (eram 1086). Os novos conferem:
- a vida, os avisos, a conta do dano, a carga e os valores inválidos;
- o limite de acertos, o raspão, os ricochetes e os contatos em que o inimigo vale como parede;
- com o `CharacterController` de verdade e inimigos parados: atravessar um ou vários, sobreviver, vários tamanhos e taxas de quadros, inimigos com vários colisores, o cancelamento e a retirada do inimigo durante os avisos e as batidas do passo descartado.

Em Play Mode, pela CLI, a 60 e a 30 quadros por segundo, com inimigos criados só durante o teste numa área vazia com chão, fora do mapa. Posições, tamanhos, ricochetes e vidas foram definidos por código, com as ofertas desligadas e os itens escondidos:
- **Inimigos parados:** 900 casos, de 1/12 a 2, com 0, 1 e 2 ricochetes, de frente e de lado, com caixas, cápsulas e `CharacterController`. O dano foi sempre o esperado. Ao matar, o Bote percorreu os 4,375 m sem se desviar. Com o inimigo vivo, usou o ricochete quando havia e nunca entrou nele.
- **Vários acertos:** com uma parede atrás e 0, 1, 2, 4 e 8 ricochetes, foram 1, 1, 2, 3 e 5 acertos num inimigo parado, nos tamanhos 1/3 e 1. Numa fila, o Bote matou 4 inimigos e acertou o quinto. Depois de acabar dentro de um inimigo morto, o Carniça não foi empurrado e andou normalmente. Andar contra um inimigo vivo não causou dano.
- **Inimigos andando:** 1296 casos, nos tamanhos 1/3 e 1, vindo, fugindo e cruzando a 1, 3 e 5 m/s. Em todos, houve pelo menos um acerto e nenhum além do limite. Ao matar, não houve desvio. Com 0,3 de *Step Offset* (o padrão), inimigos vivos com `CharacterController` subiram no Carniça de tamanho 1/3 num Bote sem ricochetes, sem sobreposição real nos 6 casos de frente medidos à parte. Com 0, não subiram em outros 6. O `TocarInimigo` só foi conferido nos testes EditMode.
- **Regras do jogo:** com um controle virtual, a carga cheia com 1, 2 e 3 Refrigerantes deu 1,5, 1,67 e 1,75 de dano. A pausa parou o Bote antes do inimigo e depois da morte dele (a 30 quadros por segundo, as duas foram depois da morte), e ele terminou a distância inteira. Com o tempo da onda zerado por código durante o Bote, inclusive por quem escutava a morte, ele parou sem acertar outro inimigo, e a onda seguinte começou normalmente.
- **Prateleiras e paredes:** em cada taxa de quadros, 12 peças do Mercadinho derrubaram um item cada, 6 delas com um inimigo morto no caminho. Uma prateleira de teste alcançada só pelo passo descartado não derrubou nada. O Bote parou ou ricocheteou numa parede de teste, conforme os ricochetes.
- **Carrinhos:** o roteiro da entrada 28, nos corredores do hortifrúti, central e Direita2, rodou de novo: 880 casos a 60 quadros por segundo e 878 a 30. Os resultados foram iguais aos de antes.

Nos testes em Play Mode, nenhum erro ou aviso apareceu no Console. O combate ainda não foi conferido com o teclado e o controle de verdade, nem numa partida, porque as cenas não têm inimigos.

---

## 30. Ajustes no Mercadinho

### Limites do banheiro e da limpeza

**Para quem joga:** nada muda. Nos tamanhos possíveis hoje, quem entra andando no banheiro ou na limpeza consegue sair. Só fica preso quem **cresce lá dentro até 2,125 ou mais**, até diminuir.

**Por dentro:**
- **Tamanhos possíveis:** com os efeitos atuais, são sempre múltiplos de 1/24. O 2,1, que entrou no banheiro e não saiu num teste da entrada 26, não é um deles. Os mais próximos são 2,083 e 2,125.
- **Testes:** `PassagensDoMercadinhoTestes` anda com o `CharacterController` pelas colisões da cena montada, sem os carrinhos. A cena abre à parte e fecha sem salvar. Os testes de caminho da planta continuam, mas não usam a física.

**Validação:** 1333 testes EditMode passando (eram 1309). Os novos conferem, nas duas salas:
- entrar e sair nos tamanhos 1 e de 1,958 a 2,083, com a entrada em 5 posições;
- não entrar em 2,125, 2,208 e 2,417, nem sair andando quando começa dentro;
- ir do início até a sala e voltar, nos tamanhos 1/3, 1, 2 e 2,083.

Em Play Mode, pela CLI, com um controle virtual a 60 quadros por segundo e com os carrinhos, os itens e as ofertas desligados. As posições e os tamanhos foram definidos por código, e as saídas foram testadas andando e, quando isso não bastou, com Botes:
- **Salas:** nas duas, entrou e saiu até 2,095. Em 2,099, entrou em 1 de 5 tentativas e precisou de um pequeno desvio para sair. De 2,1 a 2,417, não entrou, nem saiu quando começou dentro. Ao crescer até 2,125 ou mais no meio da porta da limpeza, também ficou preso.
- **Outras saídas:** de 2 a 2,417, pela entrada do meio e pelos dois caminhos até o café, sempre conseguiu voltar, mesmo quando parou antes do ponto final.

Nesses testes, nenhum erro ou aviso apareceu no Console. Crescer dentro das salas durante uma partida e a saída com o teclado e o controle de verdade ainda não foram testados.

### Mais espaço em volta da ilha de geladeiras

**Para quem joga:** dá para dar a volta completa na ilha de geladeiras **até o tamanho 2,042**. Antes, o maior tamanho testado que completava a volta era 1,7. Duas passagens ficaram mais estreitas: entre a ilha e as 2 geladeiras da parede, de 2,23 para 2,05 m, e entre as bebidas das gôndolas da direita e os caixas, de 2,29 para 2,15 m. Em 2,083, o caminho até as salas passa a ser pelo último corredor da direita, que tem um carrinho. Um Carniça muito grande ainda pode ficar preso se **crescer** num lugar estreito, até diminuir (os limites estão no README).

**Por dentro:**
- **Ilha:** foi 18 cm para o norte (z de 1,41 a 2,18) e tem a própria medida na planta (`ZDoNorteDaIlha`).
- **Gôndolas da direita:** foram 14 cm para o sul (z de -5,76 a -0,64), com as bebidas, a prateleira da parede leste e a ponta norte do percurso dos 3 carrinhos (de z = -1,63 para -1,77). Os caixas não mudaram de lugar.
- **Passagem ao sul da ilha:** foi de 1,73 para 2,05 m, a mesma medida do lado norte.
- **Cena:** foi montada de novo. Na comparação com a anterior, só mudaram de lugar as 23 peças da ilha, das gôndolas, das bebidas e da prateleira. Também mudou o percurso dos 3 carrinhos. As outras 5 diferenças são de arredondamento. No asset do nível, só mudaram as áreas sem itens novos que acompanham essas peças.

**Validação:** 1362 testes EditMode passando (eram 1333). Os novos e os ajustados conferem:
- as medidas novas e se as bebidas, a prateleira e os carrinhos acompanham as gôndolas, com corredores de 1,8, 2,1 e 2,3 m;
- com o `CharacterController` na cena montada, a volta na ilha nos dois sentidos, em tamanhos de 1/3 a 2,042, e a passagem dos caixas até 2,125;
- o limite dessas passagens: 2,083 ao sul e ao norte da ilha, e 2,167 nos caixas;
- o caminho do início até as duas salas e a volta. Ao norte da ilha, o teste agora vai até 2,042. Antes, ia até 2,083, que não passa mais ali. Um teste novo confere que 2,083 passa pelo último corredor da direita, e 2,125, não.

Em Play Mode, pela CLI, com um controle virtual. Posições, tamanhos e o momento do ciclo dos carrinhos foram definidos por código. Nos testes de passagens e crescimento, a 60 quadros por segundo, os carrinhos, os itens e as ofertas estavam desligados:
- **Passagens:** andando, a volta na ilha e o caminho ao norte dela até perto das salas funcionaram até 2,042; os corredores da direita e o caminho até perto das salas pelo último deles, até 2,083; e a passagem dos caixas, até 2,125. No tamanho seguinte, 1/24 maior, cada um deixou de funcionar.
- **Crescer:** de 1,667 a 2,417, crescendo 1/3, 1/6, 1/8 ou 1/12, andando e com Botes, em alguns pontos e com um número limitado de tentativas de saída. Nos corredores da direita, ficou preso a partir de 2,125 e, nos caixas, a partir de 2,167 (antes, 2,292). Sem os caminhos pelos corredores da direita, também ficou preso em 2,083 ao sul da ilha e perto das salas. Com eles, num segundo teste, de 2,042 a 2,167, saiu de todos os pontos em 2,083. Em frente à segunda gôndola, só saiu depois de Botes. A partir de 2,125, ficou preso perto das salas, a leste da ilha e ao sul dela, menos em frente à primeira gôndola. Ao norte da ilha, num ponto ao lado das geladeiras da parede, sempre saiu para o oeste nesse segundo teste. Quando o tamanho de antes não cabia no lugar, o caso não foi testado.
- **Peças:** com os carrinhos e as ofertas desligados, as 23 peças que mudaram de lugar derrubaram um item com o Bote, e o Carniça coletou todos. Cada peça foi testada com um tamanho: 0,333, 1 ou 1,667.

Os testes dos carrinhos (ver a entrada 28) rodaram de novo, com as ofertas desligadas e os itens escondidos. Desta vez, todos também usaram a medida das colisões da cena, que inclui as bancadas de pães:
- **As duas pontas dos 6 corredores:** 552 casos, de 0,33 a 2, a 60 quadros por segundo.
- **Aperto contra as Ofertas:** 326 casos, de 0,33 a 2, a 60 quadros por segundo.
- **Regras do jogo:** 1430 casos a 60 quadros por segundo e 1428 a 30, de 0,67 a 2, nos corredores do hortifrúti, central e nos três da direita.

Nenhuma subida nem sobreposição com os carrinhos, as peças ou as paredes. Quatro viradas foram marcadas como sem obstáculo, todas na ponta sul do corredor da esquerda, com tamanho inicial 2. O registro guardou a posição de duas delas, e nas duas o Carniça estava a menos de 15 cm de uma bancada de pães. A entrada 28 já tinha quatro viradas assim.

Nesses testes, nenhum erro ou aviso apareceu no Console. Alguns casos dos carrinhos nos tamanhos grandes não tinham lugar para o Carniça e não foram testados. Ainda não foi conferido com o teclado e o controle de verdade, nem numa partida inteira.

### Partida própria do Mercadinho

**Para quem joga:** nada muda. O Mercadinho e a Arena continuam com 3 ondas de 120 s e os mesmos itens.

**Por dentro:**
- **Assets:** o Mercadinho usa o asset novo `PartidaDoMercadinho`, uma cópia do `Partida`, que continua na Arena. Antes, as duas cenas usavam o mesmo asset. Agora, mudar a partida de uma não muda a outra.
- **Cenas:** no Mercadinho, só mudou a ligação com esse asset. A cena da Arena não mudou. O `MontadorDoMercadinho` confere se o asset novo existe e o liga a cada montagem.

**Validação:** 1364 testes EditMode passando (eram 1362). Os novos e os ajustados conferem se cada cena usa só a própria partida, as ondas do Mercadinho e todos os valores da partida da Arena.

Em Play Mode, pela CLI, com o fim do tempo, a tecla para continuar, a mudança de tamanho e a batida feitos por código. Nas duas cenas, a partida passou pelas 3 ondas, com 14 itens novos na onda 2 e 22 na 3, pelos chefes e pela vitória. Depois, recomeçou na mesma cena, na onda 1, com o cronômetro reiniciado. Com o tamanho em 0,2, uma batida levou à derrota, e a partida recomeçou do mesmo jeito. Nenhum erro ou aviso apareceu no Console. Ainda não foi conferido com o teclado e o controle de verdade.

### Ondas mais longas no Mercadinho

**Para quem joga:** cada onda do Mercadinho dura **150 s** (2:30 no cronômetro), em vez de 120 s. São 30 s a mais por onda e 1 min 30 s a mais na partida inteira, sem contar os chefes. Continuam sendo 3 ondas, com os mesmos itens. A Arena continua com 120 s.

**Por dentro:** só mudou *Duracao Da Onda* no asset `PartidaDoMercadinho`. O valor padrão de um asset novo continua em 120 s.

**Validação:** 1365 testes EditMode passando (eram 1364). O novo e o ajustado conferem os 150 s no asset do Mercadinho e que cada uma das 3 ondas começa em 2:30, ainda está em andamento aos 149,5 s e acaba aos 150 s. Outro teste confere que a Arena continua com 120 s.

Em Play Mode, pela CLI, a 60 quadros por segundo e com os carrinhos desligados, o cronômetro das 3 ondas correu por inteiro, com o Carniça parado. Cada onda começou em 2:30 e durou 150 s no tempo do jogo. Com o fim do tempo, a tecla para continuar, a mudança de tamanho e a batida feitos por código, os itens novos (14 na onda 2 e 22 na 3), os chefes, a vitória, a derrota e o recomeço também funcionaram no Mercadinho e na Arena. Nenhum erro ou aviso apareceu no Console. Ainda não foi conferido com o teclado e o controle de verdade, nem jogando uma partida inteira.

### Café no lugar do sorteio, com o Faro liberado

**Para quem joga:** no Mercadinho, se o Faro já estiver liberado quando a onda 2 ou a 3 começa, o item de habilidade é sempre um **café**, que dobra os ricochetes do Bote. Antes, podia vir outra rosquinha, que não mudava nada. Com o Faro bloqueado, o café ou a rosquinha continua sendo sorteado. Se o Faro for liberado durante a onda, o item que já entrou não muda. A quantidade de itens é a mesma, e a Arena continua com o sorteio.

**Por dentro:**
- **Regra:** fica em `ComposicaoDaOnda.SorteiaItemDeHabilidade`, em C# puro. O `ControladorDaPartida` usa o estado do ímã, e não se o componente está ligado, porque ele fica desligado entre as ondas. Por isso, a regra vale para qualquer forma de liberar o Faro.
- **Ajuste:** `DefinicaoPartida` tem o campo novo *Item Com Ima Liberado*. Vazio, que é o padrão, mantém o sorteio. Só o `PartidaDoMercadinho` está preenchido, com `Comida_Cafe`. Os outros assets de partida e as cenas não mudaram.

**Validação:** 1378 testes EditMode passando (eram 1365). Os novos e o ajustado conferem a regra nos quatro casos e o campo novo nos assets do Mercadinho e da Arena. Nas ondas 2 e 3, com 20 sorteios em cada caso, eles conferem o item que entra:
- **Mercadinho:** com o Faro liberado, sempre café. Com ele bloqueado ou sem o componente do ímã, aparecem os dois itens.
- **Arena:** com o Faro liberado, aparecem os dois itens.

Em todos, entra só um item de habilidade, e as comidas e os cristais não mudam.

Em Play Mode, pela CLI, cada caso abaixo rodou 12 vezes em cada cena, nas ondas 2 e 3. Para liberar o Faro, o Carniça foi levado por código até a rosquinha da cena e a coletou. O fim do tempo, a tecla para continuar e a escolha das ofertas também foram feitos por código:

| Caso | Mercadinho | Arena |
|---|---|---|
| Faro bloqueado | Café ou rosquinha, nas duas ondas | Café ou rosquinha, nas duas ondas |
| Faro liberado na onda 1 | **Café, nas duas ondas** | Café ou rosquinha, nas duas ondas |
| Faro liberado na onda 2 | Café ou rosquinha na onda 2 e **café na onda 3** | Café ou rosquinha, nas duas ondas |

Sempre entraram 14 itens na onda 2 e 22 na 3, com um só item de habilidade. Em outra rodada, com a mudança de tamanho e a batida também feitas por código, as 3 ondas, os chefes, a vitória, a derrota e o recomeço funcionaram nas duas cenas. Nenhum erro ou aviso apareceu no Console. Não foi testado em Play Mode liberar o Faro pela oferta da Rosquinha. Ainda não foi conferido com o teclado e o controle de verdade, nem jogando uma partida inteira.

### Itens novos nas três áreas

**Para quem joga:** no Mercadinho, os itens novos das ondas 2 e 3 também aparecem na área dos funcionários, no banheiro e na limpeza. Antes, apareciam só no salão. O fundo continua sem eles, e as portas das salas também. A quantidade de itens não mudou. Nas partidas testadas, cerca de 1 em cada 40 itens novos apareceu no banheiro, e outro tanto, na limpeza. Na área dos funcionários, eles só aparecem depois que o café da cena é coletado, porque os itens novos ficam a pelo menos 1,5 m dos que já estão no chão.

Como os itens novos entram nas salas, crescer lá dentro ficou mais fácil. A partir de 2,125, o Carniça não sai até diminuir, nem com o Bote. Uma carne coletada lá dentro já leva a esse tamanho a partir de 1,958 (47/24), e um pão, a partir de 2.

**Por dentro:** a área dos itens novos da `PlantaDoMercadinho` agora vai até a parede norte (z = 8,5). As áreas sem itens novos deixaram de incluir as três áreas e passaram a incluir as portas do banheiro e da limpeza. O fundo, as paredes, as peças e os móveis continuam nelas. O sorteio é o mesmo, e só o asset de nível do Mercadinho foi gravado de novo, pelo mesmo método do `MontadorDoMercadinho`. A cena não mudou.

A carne estragada também usa essas zonas: agora ela pode cair nas três áreas, mas não nas portas. Hoje, nenhuma batida acontece nesses lugares, porque os carrinhos só andam nos corredores.

**Validação:** 1386 testes EditMode passando (eram 1378). Os novos e os ajustados conferem:
- **Planta:** a área até a parede norte, as zonas sem itens novos, que os pontos livres ficam só no salão e nas três áreas, com corredores de 1,8, 2,1 e 2,3 m, e que dá para alcançar cada ponto livre das três áreas nos tamanhos 1/3, 1 e 1,917.
- **Sorteio:** em 200 sorteios das ondas 2 e 3, todos os itens cabem, nenhum cai no fundo, e alguns caem no banheiro e na limpeza. Na área dos funcionários, nenhum entra com o café no lugar, e alguns entram depois de coletá-lo.
- **Carne estragada:** pode cair nas três áreas, mas não no fundo nem nas portas.

Em Play Mode, pela CLI, com os carrinhos e as ofertas desligados, as ondas 2 e 3 rodaram em 72 partidas: 36 sem coletar nada antes e 36 com o café já coletado. Os tamanhos 1/3, 1 e 1,917 tiveram 24 partidas cada. Os itens novos apareceram no salão, no banheiro, na limpeza e, depois do café, na área dos funcionários, nunca no fundo nem nas portas. Com um controle virtual, o Carniça entrou nas três áreas, coletou os 156 itens que foi buscar lá e saiu em todas as vezes. Em outra rodada, as 3 ondas, os chefes, a vitória, a derrota e o recomeço funcionaram no Mercadinho e na Arena. Nenhum erro ou aviso apareceu no Console. Ainda não foi conferido com o teclado e o controle de verdade, nem jogando uma partida inteira.

### Cronômetro mais alto no Mercadinho

![O começo da partida no Mercadinho, com o cronômetro junto do topo da tela. Logo abaixo dele, os cartazes da parede a oeste da entrada do fundo aparecem inteiros](docs/atualizacoes/cronometro-mais-alto.png)

**Para quem joga:** no Mercadinho, o cronômetro subiu para perto do topo da tela. No começo da partida, ele não cobre mais o cartaz do Pão, a oeste da entrada do meio, nem o do Peixe em 4:3. A Arena não mudou.

**Por dentro:** a `HudDaPartida` tem o campo novo *Distancia Do Cronometro Ao Topo*, em pixels de referência. O padrão continua em 60, e a Arena usa esse valor sem mudar a cena. O `MontadorDoMercadinho` grava 8 no Mercadinho a cada montagem. Desta vez, só essa configuração do montador foi aplicada à cena, que mudou em uma linha.

**Validação:** 1391 testes EditMode passando (eram 1386). Os novos conferem a posição do cronômetro com o valor padrão, com 8 e com 60, e o valor gravado em cada cena: 8 no Mercadinho e 60 na Arena.

Em Play Mode, pela CLI, com os carrinhos desligados, o começo da partida foi fotografado em 16:9, 16:10 e 4:3 nas duas cenas. No Mercadinho, o texto ocupa de 8 a 61 pixels do topo, e todos os cartazes aparecem inteiros. Na Arena, ele continua de 60 a 113. Nenhum erro ou aviso apareceu no Console. O cronômetro ainda não foi conferido durante uma partida inteira, com a câmera em outras posições.

### Espelho do banheiro mais baixo

![O Carniça no banheiro. Na parede norte, o espelho termina no topo da parede, e a parte de baixo dele fica atrás da pia](docs/atualizacoes/espelho-mais-baixo.png)

**Para quem joga:** o espelho do banheiro desceu e não passa mais do topo da parede. Ele tem o mesmo tamanho e vai de 0,39 m até o topo, a 1 m. A parte de baixo e a prateleira dele ficam atrás da pia, que vai até 0,78 m.

**Por dentro:** o `ModeloDoMovel` do `MontadorDoMercadinho` pode ficar com o ponto mais alto no topo do desenho da parede, a `AlturaDoDesenhoDaParede`, em vez de ter a altura do ponto mais baixo. O espelho usa essa opção. Uma montagem nova do Mercadinho mudou só a posição dele. Desta vez, só essa posição foi aplicada à cena, que mudou em uma linha.

**Validação:** 1392 testes EditMode passando (eram 1391). O teste novo confere na cena o topo das paredes, o tamanho do espelho igual ao do modelo, o topo dele no topo da parede, a parte de baixo atrás da pia e o espelho encostado na parede. O teste dos móveis passou a aceitar modelos que vão até o topo da parede.

Em Play Mode, pela CLI, com os carrinhos desligados, o banheiro foi fotografado com a câmera do jogo. As medidas do espelho e da pia na partida são as descritas acima, e nenhum erro ou aviso apareceu no Console.

### Piso até o meio das paredes chanfradas

![A frente do Mercadinho, a sudeste. O piso de madeira vai até a parede chanfrada, sem buracos entre os dois](docs/atualizacoes/piso-cortado.png)

**Para quem joga:** junto das duas paredes chanfradas da frente, o piso tinha 4 buracos pequenos, e algumas pontas das placas apareciam do lado de fora da parede. Agora, o piso de madeira vai até o meio dessas paredes, com o mesmo desenho, sem buracos e sem pontas do lado de fora.

**Por dentro:** o `CorteDoPiso`, novo e em C# puro, diz se cada placa de 1 m fica inteira ou cortada e corta a malha dela pelas paredes, mantendo as normais, as tangentes e o desenho (UV). A `PlantaDoMercadinho` lista as placas em `PlacasDoPiso()`, com o piso indo até 0,3 m além da face de dentro das paredes, o meio delas. O `MontadorDoMercadinho` usa essa lista e guarda na cena as malhas cortadas. São 478 placas, e 14 delas são cortadas. Dessas 14, 6 são novas e fecham os buracos. Desta vez, só o piso foi aplicado à cena, com as funções do montador. Uma montagem nova deu o mesmo resultado.

**Validação:** 1412 testes EditMode passando (eram 1392). Os 20 novos conferem:
- os semiplanos, nos dois sentidos do contorno, e a recusa de contornos inválidos ou não convexos;
- as placas inteiras, cortadas e de fora, num quadrado e numa diagonal;
- o corte: área, desenho, normais, tangentes, frente dos triângulos, malhas em outra escala e sem tangentes;
- na planta, que toda a parte de dentro das paredes tem piso e que só as placas junto das paredes chanfradas são cortadas, simétricas dos dois lados.

O teste do piso na cena agora compara as placas com a planta e confere a área de cada placa cortada e que ela não passa do meio da parede.

Em Play Mode, pela CLI, com os carrinhos desligados, os dois cantos da frente foram fotografados com a câmera do jogo, com o fundo normal e com fundo magenta. Com o magenta, os buracos e as pontas, que apareciam antes, não aparecem mais. Nenhum erro ou aviso apareceu no Console.

---

## 31. Faxineiro, o primeiro inimigo

![O Carniça no salão norte do Mercadinho, na onda 2. Um faxineiro, o funcionário da limpeza de uniforme verde, vem por trás dele, quase encostando](docs/atualizacoes/faxineiro-perseguindo.png)

**Para quem joga:** nas ondas 2 e 3 do Mercadinho, os faxineiros entram em cena. São os funcionários da limpeza, do tamanho do Carniça no começo da partida.
- **Entrada:** no começo da onda 2 entra um, e depois um a cada 20 s, se houver menos de 3 vivos. Eles entram fora da tela, no salão. São no máximo 15 por partida.
- **Ronda:** andam de leste a oeste a 1,5 m/s e viram logo antes de bater em algo.
- **Perseguição:** quando o Carniça chega a 3 m e nada está no caminho, o faxineiro vai até ele em linha reta, na mesma velocidade. Ele desiste a 5 m ou quando algo fecha o caminho.
- **Toque:** encostar num faxineiro fora do Bote tira 1/12 do tamanho e joga o Carniça 1,5 m para trás, com o resto igual à batida de um carrinho. A partir do tamanho 1,5, o Carniça come o faxineiro só de encostar. Um bloqueio pronto da barreira de gelo segura o toque, e perto dela o faxineiro anda 50% mais devagar.
- **Bote:** 1 Bote derruba o faxineiro. Morto ou comido, ele derruba 1 carne e, com a mesma chance, um produto ou 2 cristais de experiência. Ele não dá experiência própria. O corpo fica 1 s caído e some.
- **Carrinhos:** empurram o faxineiro, sem dano. Sem espaço atrás dele, o carrinho volta.
- Fora das ondas e da luta com o chefe, eles param, e os vivos continuam na onda seguinte.

**Chefe faxineiro:** é o chefe da onda 1 do Mercadinho e o primeiro chefe que luta.
- Quando o tempo da onda 1 acaba, ele entra fora da tela, num lugar livre do salão.
- O jogo continua: o Carniça anda, dá o Bote, coleta e leva dano, e os carrinhos andam. O cronômetro fica em 0:00, sem mensagem no centro da tela, e a câmera continua no Carniça. Uma tecla não vence o chefe.
- Ele tem 2× o tamanho do faxineiro (cerca de 1,44 m) e vida 3. No tamanho e na velocidade iniciais, cai com 3 Botes; com o Carniça maior ou mais rápido, com menos. Ronda, persegue e machuca como os outros.
- Ele não pode ser comido só de encostar: um Carniça grande também leva a batida fraca.
- Morto, derruba 4 carnes, sem drop aleatório, e a onda 2 começa na hora. Perder durante a luta é derrota, como numa onda.
- Os chefes das ondas 2 e 3 do Mercadinho e os da Arena continuam como antes: qualquer tecla conta como vitória.

![A luta com o chefe faxineiro no salão norte, com o cronômetro da onda 1 em 0:00. O chefe, um faxineiro com o dobro do tamanho, está perto do Carniça](docs/atualizacoes/chefe-faxineiro-luta.png)

![Logo depois da luta, já na onda 2: o chefe faxineiro caído, com as 4 carnes que derrubou em volta dele, e o Carniça ao lado](docs/atualizacoes/chefe-faxineiro-carnes.png)

**Por dentro:**
- **Faxineiro:** o prefab `Faxineiro` usa o `character-employee` do Mini Shop, com as animações de andar, parar e morrer. Ele anda pelo `transform` e mede o espaço com um `CapsuleCast`. As regras ficam em C# puro: `RondaDoFaxineiro`, `PerseguicaoDoFaxineiro`, `ToqueDoFaxineiro` e `ItensDoFaxineiro`. Os valores estão no asset `Faxineiro`.
- **Toque:** a batida fraca usa `CorpoDoJogador.ReceberBatida(direcao, dano, distanciaDoTranco)`, com a mesma barreira, invulnerabilidade e carne estragada da batida dos carrinhos.
- **Itens:** o `DropDoFaxineiro` sorteia e derruba os itens com a `QuedaDoItem`.
- **Carrinhos:** o `CarrinhoVaiEVem` chama `Faxineiro.SerEmpurrado`, que limita o empurrão ao espaço livre (`Empurrao.Limitar`).
- **Reaparecimento:** a `RegraDoReaparecimento` decide a hora, e o `ReaparecimentoDosFaxineiros`, no objeto `Nivel`, acha o lugar e cria o faxineiro. Os valores estão no asset `ReaparecimentoDosFaxineiros`. O `MontadorDoMercadinho` liga o componente a cada montagem. Desta vez, só essa configuração do montador foi aplicada à cena.
- **Luta com o chefe:** a `DefinicaoPartida` ganhou *Ondas Com Luta* (no Mercadinho, a onda 1). No fim de uma dessas ondas, o `CicloDaPartida` vai para o estado `LutaComChefe`, e não para `ChefeDaOnda`. O `EmJogo` vale na onda e na luta, e a pausa, as ofertas, os avisos dos itens, o nível e os faxineiros passaram a usá-lo.
- **Chefe faxineiro:** o `ReaparecimentoDosFaxineiros` traz o chefe (*Prefab Do Chefe* do asset) fora da tela e, quando ele morre, chama `ControladorDaPartida.VencerLuta`, que começa a onda seguinte com os itens novos. Sem chefe para trazer, a luta acaba na hora, com um erro no Console. O prefab `FaxineiroChefe` é uma variante do `Faxineiro`, com escala 2 e vida 3, e o asset `FaxineiroChefe` desliga o drop aleatório e o *Pode Ser Comido*.

**Validação:** 1642 testes EditMode passando (eram 1412). Os novos conferem a ronda, a perseguição, o toque, os itens, o empurrão dos carrinhos, o reaparecimento e a luta com o chefe, com os valores inválidos, além dos prefabs, dos assets e da cena do Mercadinho.

Em Play Mode, pela CLI, os faxineiros foram criados ou postos no lugar por código:
- **Ronda:** andou 6 m em 4 s e virou antes das paredes, dos móveis e do Carniça parado, com cerca de 8 cm de folga. Na pausa e no chefe, parou.
- **Toque:** a batida fraca, o tranco de 1,5 m, a barreira (bloqueio e lentidão pela metade) e comer a partir do tamanho 1,5 deram os valores esperados. Durante o Bote, o toque não machucou.
- **Itens:** em 40 mortes, 21 deram um produto e 19 deram cristais, sem nenhum item encostado em algo sólido. Os itens de uma morte no salão foram coletados.
- **Perseguição:** começou a 2,98 m, alcançou e bateu no Carniça parado, desistiu a 5 m e não perseguiu com uma parede no caminho.
- **Carrinhos:** o faxineiro foi empurrado sem dano e sem entrar no carrinho nem nas paredes. Contra uma parede de teste, o carrinho voltou.
- **Reaparecimento:** na onda 1, ninguém entrou. Na onda 2, entraram aos 0, 20 e 40 s, todos fora da vista da câmera, longe do Carniça e sem nada sólido no lugar. A vez dos 60 s se perdeu com 3 vivos, e, depois de uma morte, a dos 80 s criou outro. No chefe da onda 2, ninguém entrou, e os vivos pararam. Na onda 3, o relógio continuou e criou o seguinte perto dos 18 s.
- **Luta com o chefe:** a onda 1 acabou pelo cronômetro, e o chefe entrou fora da vista, longe do Carniça e sem nada sólido no lugar, com escala 2 e vida 3. Durante a luta, os controles continuaram ligados, os carrinhos andaram, o cronômetro ficou em 0:00, o centro da tela ficou sem mensagem, o Bote funcionou e o `Continuar`, que qualquer tecla chama, foi ignorado.
- **Chefe faxineiro:** posto no salão por código, ele perseguiu e bateu no Carniça, que perdeu 1/12. Com o Carniça no tamanho 2, ele também bateu, sem ser comido. No tamanho inicial, cada Bote tirou 1 de vida, e o terceiro o derrubou. Caíram 4 carnes a 0,5 m dele, sem produto nem cristal, a onda 2 começou na hora e o reaparecimento criou o primeiro faxineiro dela. Numa rodada à parte, a derrota durante a luta desligou os controles.

As imagens são da câmera do jogo. Na primeira, o faxineiro foi posto no salão por código; nas do chefe, ele entrou pela luta e depois foi posto perto do Carniça por código. Nos testes em Play Mode, nenhum erro ou aviso apareceu no Console. O faxineiro e o chefe ainda não foram conferidos com o teclado e o controle de verdade.

---

## 32. Poça de sangue

![Um faxineiro caído no salão norte, logo depois de morrer pelo Bote, sobre uma poça de sangue bordô de borda irregular, com a carne e o produto que ele derrubou em volta](docs/atualizacoes/poca-de-sangue-nova.png)

**Para quem joga:** no Mercadinho, todo faxineiro que morre, pelo Bote ou comido, deixa uma poça de sangue no chão.
- **Tamanho:** 1,2 m de largura. A do chefe faxineiro tem 2,4 m.
- **Formato:** a borda é irregular, diferente em cada poça, e varia até 15% em volta do raio.
- **Aparecer:** a poça cresce dos pés do faxineiro até o tamanho em 0,5 s. Na pausa e nas ofertas, ela para de crescer.
- **União:** poças com até cerca de 0,5 m entre as bordas se ligam por uma ponte de sangue, e as sobrepostas viram uma mancha só.
- **Duração:** as poças ficam a partida toda, de uma onda para a outra, até um faxineiro limpá-las.
- **Limpeza:** um faxineiro vivo, inclusive o chefe, limpa 0,5 m² por segundo de cada poça que toca o corpo dele. A poça encolhe e some: parado sobre ela, ele limpa uma poça comum em cerca de 2,3 s e a do chefe em cerca de 9 s. A ronda dele não muda, e os corpos não limpam.
- **Paredes e móveis:** a morte de um faxineiro a até 1 m de uma parede ou de um móvel deixa nele um respingo de 0,6 m (1,2 m no chefe), na altura do corpo. O Carniça fica sujo no sangue e por 3 s depois de sair. Sujo, ao bater numa parede ou num móvel, andando ou no Bote, deixa uma mancha de 0,8× a largura dele, uma a cada 0,4 m. O chão, os carrinhos e os inimigos não mancham. As manchas ficam a partida toda, até 150; com mais, a mais antiga some.
- **Visual:** bordô (a cor "Sangue" da paleta), rente ao chão, com a borda um pouco elevada que brilha com a luz, como um líquido.
- **Recarga do Bote:** enquanto o centro do Carniça está no sangue, numa poça ou numa ponte, a recarga do Bote passa 4× mais rápido: os 5 s viram 1,25 s. Várias poças dão o mesmo efeito, e só o corpo encostando não conta. O avanço do Bote não muda.
- **Escorregar:** no sangue, só o Carniça escorrega. A velocidade dele muda aos poucos, a até 6 m/s²: ele leva cerca de 0,6 s (e 1 m) para parar e cerca de 1,2 s para dar meia-volta. Nas paredes e nos móveis, desliza ao longo deles. Fora do sangue, o controle volta a ser imediato. Depois de um Bote ou de um tranco no sangue, o andar recomeça parado, e, carregando o Bote, ele desliza até parar.
- **Ricochete grátis:** o Bote que bate num ponto de parede ou de móvel com sangue ricocheteia sem gastar ricochete, mesmo sem nenhum sobrando, mas não recomeça a distância, então sempre termina. Só vale a mancha que já existia quando o Bote começou: o Bote sujo que mancha uma parede limpa para nela (ou gasta um ricochete), e a mancha vale a partir do próximo Bote. Carrinhos e inimigos nunca dão ricochete grátis.

![Várias poças no salão norte: duas a menos de 0,5 m uma da outra, ligadas por uma ponte de sangue, e outras mais afastadas, separadas](docs/atualizacoes/pocas-de-sangue-unidas.png)

![O Carniça no meio de uma poça de sangue, ligada por uma ponte a outra poça, logo depois de um Bote, com a recarga passando 4× mais rápido](docs/atualizacoes/recarga-na-poca-de-sangue.png)

![Um faxineiro parado sobre uma poça de sangue já menor, que ele está limpando, ao lado de outra poça intacta](docs/atualizacoes/faxineiro-limpando-poca.png)

![As geladeiras do fundo do salão norte com manchas de sangue nas portas, deixadas pelo Carniça sujo raspando nelas, e a poça grande na frente delas](docs/atualizacoes/paredes-com-sangue.png)

**Por dentro:**
- **Campo de sangue:** as poças ficam no `CampoDeSangue` (C# puro). Cada uma soma uma contribuição que acaba a certa distância, e o sangue existe onde a soma chega ao limiar da borda. Por isso, as poças próximas se unem sozinhas. A borda irregular entra no limiar, para não atrapalhar a união.
- **Desenho:** o `SangueNoChao`, no objeto `Nivel/Sangue`, é um plano rente ao chão, com o shader novo `ColetorDeCristais/SangueNoChao`. Ele faz a mesma conta em cada pixel e calcula o brilho da borda com a luz principal e as sombras. Assim, o que o jogo trata como sangue (`Contem`) é o que aparece na tela.
- **Faxineiro:** o componente novo `SangueDoFaxineiro`, nos prefabs `Faxineiro` e `FaxineiroChefe`, cria a poça quando a vida acaba, com a escala do faxineiro e a semente do sorteio do nível.
- **Limpeza:** vivo e com o nível em jogo, o `SangueDoFaxineiro` chama a cada quadro o `SangueNoChao.Limpar`, que tira a área do tamanho final de cada poça com `CampoDeSangue.Limpar`. O alcance é o raio do colisor do faxineiro vezes a escala, para a poça sumir mesmo com ele parado fora do centro dela.
- **Paredes:** as manchas ficam no `ManchasDeSangue` (C# puro), com o espaço mínimo, o limite e a mesma borda irregular das poças, e são desenhadas pelo `MarcasDeSangue`, no objeto novo `Nivel/Manchas`, em quadrados colados na superfície com o shader novo `ColetorDeCristais/ManchaDeSangue` (material `ManchaDeSangue`). O `SangueDoFaxineiro` acha a parede do respingo com raios horizontais, e o `SangueDoJogador` guarda as batidas do Carniça sujo e as transforma em manchas no fim do quadro.
- **Recarga:** a `InvestidaDoJogador` ganhou o `Atributo` `RitmoDaRecarga` (base 1), que a `Investida.Atualizar` usa só na recarga. O `SangueDoJogador`, no `Jogador`, põe nele um modificador ×4 (`RecargaNaPoca`) enquanto o centro do Carniça está no sangue e o tira ao sair.
- **Ricochete grátis:** o `Investida.TentarRicochetear` ganhou o modo grátis, que só reflete a direção, sem gastar, sem contar como usado e sem recomeçar a duração. A `InvestidaDoJogador` guarda o ponto de cada batida e pergunta ao `ParedeEnsanguentada`, ligado pelo `SangueDoJogador`, se ele tem sangue. Cada mancha ganhou a ordem de criação, e o `SangueDoJogador` guarda quantas existiam fora do Bote, para só as anteriores a ele contarem.
- **Escorregar:** o `MovimentoDoJogador` ganhou o chão escorregadio (`Escorregar`), em que a velocidade do andar muda pela `CalculadoraDeMovimento.Deslizar` e, depois do `Move`, vira a velocidade real do `CharacterController`. O `SangueDoJogador` liga e desliga o escorregar com o sangue e zera a velocidade num tranco.
- **Valores:** ficam no asset novo `Sangue` (`DefinicaoSangue`), e a cor e o brilho, no material `SangueNoChao`. O `MontadorDoMercadinho` cria o `Nivel/Sangue` e liga o `SangueDoJogador` a cada montagem. Desta vez, só essa configuração do montador foi aplicada à cena.

**Validação:** 1798 testes EditMode passando (eram 1642). Os novos conferem os valores e o alcance das poças, a borda irregular, a união e a separação perto da folga, o crescimento, o limite de poças, o plano e o material do sangue, a poça na morte do faxineiro e do chefe, a recarga no ritmo do sangue (dentro, fora, na ponte, com várias poças e ao sair), o deslizar (acelerar, parar, meia-volta, carga, suspensão, tranco e quadros curtos), a limpeza (a área tirada, até sumir, a do chefe, duas poças, uma espalhando, o alcance do corpo, o faxineiro parado fora do centro, morto e sem nível), as manchas das paredes (o espaço mínimo, o limite, a borda irregular, o desenho, as superfícies que mancham, o respingo perto, longe, do chefe e atrás de um inimigo, e o Carniça sujo, limpo e com batidas próximas), o ricochete grátis (sem ricochetes, com um sobrando, entre duas paredes, de raspão, no último trecho, só depois de a mancha aparecer, a mancha feita durante o Bote só no próximo, a ordem das manchas e nunca no carrinho) e os valores inválidos, além dos prefabs, do asset e da cena do Mercadinho.

Em Play Mode, pela CLI, os faxineiros foram postos no salão por código:
- **Bote:** um faxineiro morto pelo Bote deixou a poça no lugar do corpo, que chegou a 0,28 m de raio em 0,12 s e a 0,6 m no fim.
- **Tempo parado:** com o tempo do jogo parado por 0,4 s (o `Time.timeScale` em 0, como a pausa faz), a poça não cresceu. Depois, chegou ao tamanho.
- **União:** com quatro faxineiros mortos por código, duas poças a 0,4 m entre as bordas se uniram (campo de 1,04 no meio), e duas a 0,7 m ficaram separadas (0,61 no meio).
- **Imagem e campo:** na câmera do jogo, os 465 pontos com sangue pelo `Contem` saíram bordô, e nenhum dos 1965 pontos sem sangue em volta saiu bordô.
- **Chefe:** o chefe faxineiro entrou pela luta no fim da onda 1 e foi morto por código. A poça dele chegou a 1,2 m de raio, com sangue a 1 m do centro e sem sangue a 1,45 m.
- **Ondas:** as 8 poças continuaram na onda 3.
- **Recarga:** depois de cada Bote, o Carniça foi posto no lugar por código e a recarga foi medida até o fim. No centro de uma poça e na ponte entre duas, ela passou 3,98× e 3,99× mais rápido (4,3 s em 1,09 s). Fora do sangue e com o centro a 0,8 m de uma poça, só com o corpo encostando, passou no tempo normal. Começando na poça e saindo depois de 0,5 s, a recarga passou 4× dentro e 1× fora. Com o tempo do jogo parado, ela não andou.
- **Escorregar:** numa poça grande criada por código, com o analógico de um controle virtual, o Carniça chegou a 3,5 m/s em 0,58 s, parou 0,58 s depois de soltar, deslizando 1 m, e deu meia-volta em 1,16 s. Saindo da poça e soltando, parou na hora. Na diagonal contra uma geladeira, a velocidade contra ela ficou em zero e a velocidade ao longo dela continuou, sem entrar nela. Depois de um Bote que parou na geladeira, o andar recomeçou do zero, e não em 3,5 m/s. Depois de um tranco, a velocidade do andar ficou em zero. Carregando o Bote, ele deslizou até parar. Na pausa de verdade (botão Start), ele ficou parado e, ao fechar, continuou deslizando.
- **Limpeza:** um faxineiro vivo, posto na ronda para atravessar uma poça, tirou 0,498 m² dela nos 0,99 s em que o corpo a tocou (0,5 m²/s daria 0,494). Um faxineiro com a ronda desligada por código, parado a 0,18 m do centro de uma poça, a limpou até sumir em 2,27 s (a conta dá 2,26). O chefe, parado da mesma forma, limpou 0,500 m² por segundo. O corpo de um faxineiro morto ficou 0,9 s sobre a própria poça, e ela não diminuiu. Com o tempo do jogo parado por 0,4 s, a poça não mudou.
- **Paredes:** um faxineiro morto a 0,6 m de uma geladeira deixou uma mancha de 0,6 m nela, a 0,41 m do chão. O chefe, a 0,9 m, deixou uma de 1,2 m, a 0,82 m do chão. Num ponto com o sólido mais perto a 1,8 m do centro, não houve respingo. Sujo numa poça, o Carniça raspou para o oeste ao longo da fileira de geladeiras e deixou de 9 a 10 manchas, com no mínimo 0,4 m entre elas na mesma peça. Fora do sangue, 1 s depois ainda manchou; 4,3 s depois, já limpo, não. Um Bote sujo contra a geladeira deixou uma mancha no ponto da batida. A largura das manchas acompanhou o tamanho do Carniça na hora (0,8× a largura dele em cada caso).
- **Ricochete grátis:** sem café (0 ricochetes), com o controle virtual, Botes para o norte contra uma geladeira, a 1,6 m dela. Sujo, contra a geladeira limpa, o Bote parou nela e a manchou no ponto da batida. Limpo, contra o mesmo ponto, já manchado, ricocheteou e voltou para o sul, virado para o sul, num caminho de 4,32 m (a distância de um Bote é 4,375 m: não recomeçou). Limpo, contra um ponto limpo da fileira, parou. Com 1 ricochete, no ponto manchado, ricocheteou de graça: continuou com 1 ricochete, 0 usados, e o caminho foi de 4,30 m.

As imagens são da câmera do jogo; os faxineiros e o Carniça foram postos no salão por código. Nos testes em Play Mode, nenhum erro ou aviso apareceu no Console. A poça de um faxineiro comido usa a mesma morte do Bote e foi conferida só nos testes EditMode. O desenvolvedor conferiu no jogo o visual, a recarga, o escorregar, a limpeza, as manchas e o ricochete grátis.

---

## 33. Chefe da arena

![O monstro de carne no fim do corredor central do Mercadinho, com a mensagem "Chefe da arena!" no centro da tela e o cronômetro da onda 3 em 0:00](docs/atualizacoes/chefe-da-arena-apresentacao.png)

**Para quem joga:** no Mercadinho, o chefe da onda 3, o monstro de carne, agora luta.
- **Apresentação:** quando o tempo da onda 3 acaba, o jogo para, a câmera vai até ele, mostra "Chefe da arena!" e volta ao Carniça, em 2,1 s. A tecla não pula a apresentação, e o Carniça fica travado até a luta começar.
- **Perseguição:** ele persegue o Carniça a 2 m/s, com a animação de andar, contornando as peças, as paredes e os móveis, e para a 0,1 m dele. Entra no fundo, na área dos funcionários, no banheiro e na limpeza: não há mais refúgio.
- **Batida forte:** quando encosta, o Carniça encolhe 1/4 e é jogado 3 m, em qualquer tamanho; ele nunca é comido. A barreira de gelo bloqueia a batida e, perto do Carniça, o deixa 50% mais lento.
- **Vida 3:** cai com o Bote, com o dano normal: maior, mais rápido ou com ricochetes, o Carniça precisa de menos acertos.
- **Membros:** a cada ponto de vida perdido, cai um membro: o braço esquerdo, o braço direito e, no golpe final, a cabeça. O pedaço voa para o lado do membro e vira um item que vale por duas carnes: tamanho +1/3 e 4 pontos de experiência, com o cartaz novo "Membro do chefe".
- **Carne:** com uma carne crua no chão a até 6 m, ele vai buscá-la antes do Carniça. Ao comer, recupera 1 de vida, e o último membro que caiu volta. A carne estragada não conta.
- **Morte:** caem a cabeça e 4 carnes em volta. Ele tomba para trás, fica 1 s no chão e some, e só então vem a vitória ("Arena concluída!").
- **Carrinhos:** um carrinho que chega a ele pela frente volta, sem empurrá-lo.
- **Onda 2:** o chefe continua só aparecendo, e qualquer tecla continua.

![O monstro de carne andando pelo corredor central na direção do Carniça, que espera parado logo à frente dele](docs/atualizacoes/chefe-da-arena-perseguindo.png)

![O monstro de carne, sem o braço esquerdo, indo até uma carne crua no chão, à frente dele; o pedaço do braço está caído ao lado. O Carniça está mais abaixo, à direita](docs/atualizacoes/chefe-da-arena-indo-a-carne.png)

![O monstro de carne tombado para trás, sem os braços e a cabeça, com as quatro carnes da morte e os pedaços dos membros em volta](docs/atualizacoes/chefe-da-arena-tombado.png)

![O cartaz "Membro do chefe" à direita da tela, com o pedaço do braço, o preço de 13,13 o quilo e a dica, logo depois da coleta](docs/atualizacoes/chefe-da-arena-cartaz-do-membro.png)

**Por dentro:**
- **Partida:** a última onda pode ter luta (*Ondas Com Luta*), e a `DefinicaoPartida` ganhou o *Tempo De Apresentacao*. No `CicloDaPartida`, a luta da última onda começa pela apresentação (`EmApresentacao`, avançada pelo `AvancarApresentacao`), e vencer a luta leva à vitória. O `PartidaDoMercadinho` tem luta nas ondas 1 e 3 e 2,1 s de apresentação.
- **Chefe:** o componente novo `ChefeDaArena`, com o asset `ChefeDaArena` (`DefinicaoChefeDaArena`), fica no prefab novo `ChefeTutorial`, uma variante do visual do chefe com cápsula (0,9 m de raio e 3 m de altura) e `VidaDoInimigo` de vida 3. Ele reaproveita o toque e o passo da perseguição do faxineiro, e a medida da cápsula saiu do `Faxineiro` para a classe nova `MedidaDaCapsula`, comum aos dois. Só age na luta com o chefe da arena e, quando morre, chama o `ControladorDaPartida.VencerLuta`.
- **Animação:** o controlador `ChefeTutorial` ganhou o bool `Andando` e as transições entre os estados `Parado` e `Andando`.
- **Carrinhos:** o `CarrinhoVaiEVem` volta diante de um `ChefeDaArena` vivo à frente.
- **Caminho:** o `MontadorDoMercadinho` gera uma malha de navegação da geometria fixa (com o `NavMeshBuilder`, para um agente de 1 m de raio) e a grava no asset novo `NavegacaoDoMercadinho`; o componente novo `MalhaDeNavegacao`, no objeto `Nivel`, a liga na cena. O chefe calcula o caminho a cada 0,25 s e anda até o próximo canto, escolhido pela classe nova `CaminhoDoChefe`. Sem malha, volta a andar em linha reta.
- **Membros e morte:** a classe nova `MembrosDoChefe` diz quantos membros faltam pela vida e quais caem e voltam. O chefe deixa o osso de cada membro que falta com escala zero, depois da animação, e derruba o pedaço com a `QuedaDoItem`. A struct nova `MorteDoChefe` dá o tempo do tombo e do chão; ele some apagando os desenhos e só então chama o `VencerLuta`. A escolha do lugar livre dos itens saiu do `DropDoFaxineiro` para a classe nova `LugarDosItens`, comum aos dois.
- **Pedaços:** a ferramenta nova da Editor `CortadorDeMembros`, com a classe pura `RecorteDaMalha`, recorta do modelo a malha de cada membro pelos ossos e cria as variantes `Membro_BracoEsquerdo`, `Membro_BracoDireito` e `Membro_Cabeca` do `Cristal`, com a definição nova `MembroDoChefe`, o efeito `EfeitoTamanhoMembro` e o cartaz só de aviso `CartazMembroDoChefe`. As malhas ficam junto do modelo, e o `CREDITOS.md` e a licença dele registram a modificação.
- **Carne:** a classe nova `AlvoDoChefe` escolhe a carne mais perto ao alcance. A `Vida` e a `VidaDoInimigo` ganharam `Curar`, que não passa da máxima nem cura um morto, e o aviso `Curou`.

**Validação:** 1918 testes EditMode passando (eram 1811). Os novos conferem os valores do chefe e os inválidos, o prefab, o asset, o controlador de animação e a cena do Mercadinho, a perseguição (velocidade, direção, parada na folga sem entrar no Carniça e sem o Carniça), a batida forte em qualquer tamanho, a barreira, o Bote contra ele, quando ele luta, e o carrinho diante do chefe, atrás dele e morto. Também conferem a malha de navegação (caminho até o fundo, as três áreas menores e os 6 corredores, e a distância das peças e paredes), o contorno de uma parede sem entrar nela, o Carniça grande, os membros pela vida (inclusive com dano fracionado), o recorte da malha, os pedaços e o item novo, a morte com o tombo, o tempo no chão e a vitória depois de sumir, a escolha da carne (perto, longe, estragada, caindo e coletada antes), comer e o membro voltando, e a cura.

Em Play Mode, pela CLI, com os carrinhos desligados e o tempo das ondas adiantado por código:
- **Apresentação:** no fim da onda 3, o estado passou a `ChefeDaArena`, com os controles do Carniça desligados, e a câmera foi até o chefe. A tecla (o `Continuar`) não mudou nada, e a luta começou sozinha depois de 2,1 s, com os controles de volta.
- **Perseguição:** com o Carniça parado 5 m ao sul, o chefe andou 1 m a cada 0,5 s, no estado `Andando` do animador, e parou a 0,1 m dele.
- **Batida forte:** o Carniça foi de 1,5 a 1,25 e parou a 2,84 m do lugar da batida, com tranco e invulnerabilidade.
- **Barreira:** com o sorvete, o chefe andou 0,69 m em 0,5 s perto do Carniça, e a batida foi bloqueada, sem encolher.
- **Bote:** com o Carniça em 1,5, o primeiro Bote tirou 2,76 de vida, e o segundo o matou. O colisor desligou, e a partida foi à vitória.
- **Onda 2:** o chefe só apareceu, e a tecla continuou.
- **Caminho:** com o Carniça parado atrás das peças, no corredor da direita, no hortifrúti, no fundo, no banheiro, na área dos funcionários e na limpeza, o chefe contornou as peças e chegou a ele nos 6 lugares, em 6 a 23 s, sem ficar parado.
- **Membros:** um ponto de dano por código derrubou o braço esquerdo: o osso ficou com escala zero, e o pedaço caiu a 1,5 m do centro dele. Com o pedaço posto no Carniça, ele foi coletado: o tamanho foi de 1,5 a 1,833, e o cartaz "Membro do chefe" apareceu.
- **Carne:** com o braço esquerdo caído e uma carne posta 3 m à frente, ele foi até ela e a comeu em 1,1 s: a vida voltou a 3, e o braço voltou.
- **Morte:** caíram os pedaços que faltavam e 4 carnes em volta; ele tombou (54° em 0,3 s, 90° em 0,5 s), e a vitória veio 1,5 s depois da morte.

As imagens são da câmera do jogo; o Carniça, o chefe e a carne foram postos no lugar por código, e o dano no chefe foi dado por código. Nos testes em Play Mode, nenhum erro ou aviso apareceu no Console. Os carrinhos diante do chefe foram conferidos só nos testes EditMode. A luta ainda não foi jogada com teclado nem com controle.

---

## Como registrar uma nova atualização
1. Acrescente uma seção no fim, com o próximo número, seguindo o mesmo formato: **Para quem joga**, **Por dentro** e **Validação**, com o número de testes passando.
2. Não registre aqui planejamento, cronograma ou dados pessoais (veja a regra no `CLAUDE.md`).
3. Imagens em `docs/atualizacoes/`, com nomes descritivos em minúsculas e hífens. Com a Editor aberta e o jogo em Play Mode:
   ```powershell
   unity command capture game_view --project-path . -- --source camera --width 1280 --height 720 --output-path Temp/captura.png
   ```
   Depois, copie o arquivo de `Temp/` para `docs/atualizacoes/`.
4. Animações: grave os quadros com o `GravadorDeQuadros`, uma ferramenta só da Editor em `Assets/Scripts/Ferramentas/`. Ele fixa `Time.captureFramerate`, move o personagem por um roteiro de entradas simuladas e salva a câmera do jogo em `Temp/quadros/`. Com a Editor aberta na cena Arena:
   ```powershell
   unity command editor.playmode start --project-path .
   unity command script eval --project-path . --code "ColetorDeCristais.Ferramentas.GravadorDeQuadros.Iniciar();"
   unity command job wait --project-path . -- --condition '{"member":"ColetorDeCristais.Ferramentas.GravadorDeQuadros.Concluido","op":"equals","value":true}' --timeout 120
   unity command editor.playmode stop --project-path .
   ```
   Se a Editor estiver sem foco, rode antes `unity command editor set_auto_tick` e `unity command editor.playmode set_run_in_background`. Depois da gravação, desligue os dois (`-- --enabled=false`). Para outro percurso, tamanho ou duração, edite os campos do componente (`etapas`, `largura`, `altura`, `quadrosPorSegundo`).

   Depois junte os quadros num PNG animado com a ferramenta do projeto, que usa só Python, sem pacotes extras:
   ```powershell
   python ferramentas/montar_apng.py Temp/quadros docs/atualizacoes/<nome>.png 50
   ```
   O último número é a duração de cada quadro em ms (50 = 20 quadros por segundo). Cada quadro depois do primeiro guarda só a região que mudou. A animação de movimento tem 147 quadros de 480×270 e ocupa cerca de 1,3 MB. Use sempre a câmera do jogo, para a animação mostrar o visual real.
