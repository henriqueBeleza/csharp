Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 1 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Qual seu nome: ");
string nome = Console.ReadLine();
Console.WriteLine($"Ola {nome}, sua jornada de 100 horas no mundo do C# começou. Boa Sorte!.");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 2 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Qual foi sua pontuação da primeira fase: ");
int pontos1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Qual foi na segunda fase? ");
int pontos2 = Convert.ToInt32(Console.ReadLine());
Console.Write($"O total da sua pontuação foi de:{pontos1 + pontos2} ");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 3 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Valor de uma poção (em ouro): ");
double ouro = Convert.ToInt32(Console.ReadLine());
Console.Write("Quantas poções deseja: ");
int pocoes = Convert.ToInt32(Console.ReadLine());
Console.Write($"O valor total e de; {ouro * pocoes} (ouros) ");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 4 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Medida em metros: ");
int metros = Convert.ToInt32(Console.ReadLine());
Console.Write($"Medida em pixels: {metros * 64}");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 5 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Valor de xp da primeira partida: ");
double xp1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Valor de xp da segunda partida: ");
double xp2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Valor de xp da terceira partida: ");
double xp3 = Convert.ToDouble(Console.ReadLine());
Console.Write($"A media de xp das ultimas tres partidas e de  {(xp1 + xp2 + xp3) / 3}");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 6 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Escreva o valor da temperatura em C°: ");
double celsius = Convert.ToDouble(Console.ReadLine());
double F = (celsius * 1.8) + 32;
Console.Write($"A temperatura em Fahrenheit0 {F}");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 7 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Informe o ID da skin: ");
int id = Convert.ToInt32(Console.ReadLine());
Console.Write($"O id escrito foi {id}, o antecessor a ele é {id - 1}, o sucessor a ele é {id + 1}");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 8 ======");
Console.WriteLine("========================");
Console.WriteLine();

int hptotal = 100;
Console.Write("HP atual: ");
int hp = Convert.ToInt32(Console.ReadLine());
if (hp <= hptotal * 0.20)
{
    Console.Write("ALERTA! Vida Critica. tome poção");
}
else
{
    Console.WriteLine("HP estavel");
}

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 9 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Qual sua idade: ");
int idade = Convert.ToInt32(Console.ReadLine());
if (idade >= 18)
{
    Console.Write("Autorizado");
}
else
{
    Console.WriteLine("Negado");
}

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 10 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Eliminações Time alpha: ");
int timeA = Convert.ToInt32(Console.ReadLine());
Console.Write("Eliminações Time Omega: ");
int timeO = Convert.ToInt32(Console.ReadLine());
if (timeA > timeO)
{
    Console.Write("Time Alpha ganhou");
}
if (timeO > timeA)
{
    Console.Write("Time Omega ganhou");
}
if (timeA == timeO)
{
    Console.WriteLine("empate");
}

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 11 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("Qual seu id? ");
double registro = Convert.ToDouble(Console.ReadLine());
if (registro % 2 == 0)
{
    Console.Write("Você faz parte dos Magos do alvorecer");
}
else
{
    Console.Write("Você faz parte dos Guerreiros da noite");
}

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 12 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("Nome de usuario: ");
string usuario = Console.ReadLine();
Console.WriteLine("Senha: ");
int codigo = Convert.ToInt32(Console.ReadLine());
if (usuario == "godmod")
{
    if (codigo == 666)
    {
        Console.Write("Trapaça ativada! Modo imortal Habilitado ");
    }
}
else
{
    Console.Write("Codigo invalido");
}

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 13 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Peso geral dos itens: ");
double peso = Convert.ToDouble(Console.ReadLine());
if (peso > 50)
{
    Console.Write("Sobrecarga de peso");
}
else
{
    Console.WriteLine("Consegue correr normalmente");
}

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 14 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("Qual sua pontuação de ranqueamento (MMR)");
int mmr = Convert.ToInt32(Console.ReadLine());
if (mmr <= 1000)
{
    Console.WriteLine("Rank Bronze");
} 
else if(mmr >= 1000 && mmr <= 2000)
{
    Console.WriteLine("Rank Prata");
} 
else
{
    Console.WriteLine("Rank Ouro");
}

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 15 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("--- Spawner Sequencial de Inimigos ---");
for (int i = 1; i <= 50; i++)
{
    Console.WriteLine($"Inimigo #{i} gerado.");
}

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 16 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("O escudo do Boss será ativado nos seguintes rounds:");
for (int i = 2; i <= 100; i += 2)
{
    Console.WriteLine($"Round {i}");
}

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 17 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("--- 17. Contagem Regressiva do Round ---");
for (int i = 10; i >= 0; i--)
{
    Console.WriteLine(i);
}
Console.WriteLine("FIGHT! COMEÇOU O ROUND!");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 18 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("--- Farm Semanal Acumulado ---");
int totalMoedas = 0;

for (int i = 1; i <= 7; i++)
{
    Console.Write($"Moedas farmadas no Dia {i}: ");
    totalMoedas += Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine($"\nMontante total arrecadado na semana: {totalMoedas} moedas.");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 19 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.Write("Qual o dano base do ataque do herói? ");
double danoBase = Convert.ToDouble(Console.ReadLine());

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{i}x Acertos | Dano Total: {danoBase * i}");
}

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 20 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("---  Quebrador de Baús (Tentativas) ---");
string senha = "";

while (senha != "ABRACADABRA")
{
    Console.Write("Tente adivinhar a palavra-chave do baú lendário: ");
    senha = Console.ReadLine();

    if (senha != "ABRACADABRA")
    {
        Console.WriteLine("Incorreto! O baú permanece trancado.\n");
    }
}
Console.WriteLine("Baú destrancado! Você encontrou itens lendários!");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 21 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("--- Dungeon Customizável ---");
Console.Write("Quantas salas (N) a dungeon terá? ");
int nSalas = Convert.ToInt32(Console.ReadLine());

double somaDificuldade = 0;

for (int i = 1; i <= nSalas; i++)
{
    Console.Write($"Dificuldade da Sala {i} (1 a 100): ");
    somaDificuldade += Convert.ToDouble(Console.ReadLine());
}

double media = somaDificuldade / nSalas;
Console.WriteLine($"\nA média de dificuldade geral do mapa é: {media}");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 22 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("--- Simulador de Drop Rate (Loot Box) ---");
int lootComum = 0;
int lootRaro = 0;

for (int i = 1; i <= 10; i++)
{
    Console.Write($"Raridade da {i}ª caixa (0 a 100): ");
    int raridade = Convert.ToInt32(Console.ReadLine());

    if (raridade < 50)
    {
        lootComum++;
    }
    else
    {
        lootRaro++;
    }
}

Console.WriteLine("\n--- Balanço do Inventário ---");
Console.WriteLine($"Loot Comum: {lootComum}");
Console.WriteLine($"Loot Raro: {lootRaro}");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 23 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("--- Recorde Absoluto de Pontos (High Score) ---");
int maiorPontuacao = 0;
int pontuacaoAtual = -1;

Console.WriteLine("Digite as pontuações dos jogadores. (Digite 0 para encerrar)");

while (pontuacaoAtual != 0)
{
    Console.Write("Pontuação: ");
    pontuacaoAtual = Convert.ToInt32(Console.ReadLine());

    if (pontuacaoAtual > maiorPontuacao)
    {
        maiorPontuacao = pontuacaoAtual;
    }
}
Console.WriteLine($"\nA Captação foi encerrada. Maior pontuação registrada: {maiorPontuacao}");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 24 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("--- Gasto e Esvaziamento de Mana ---");
int mana = 1000;

while (mana > 0)
{
    Console.WriteLine($"Mana Atual: {mana}");
    Console.Write("Quanto de mana o feitiço custou? ");
    int gasto = Convert.ToInt32(Console.ReadLine());

    mana -= gasto; // Subtrai a mana gasta do total
}

Console.WriteLine("\nMana Esgotada! Recarregue.");

Console.WriteLine();
Console.WriteLine("========================");
Console.WriteLine("===== Atividade 25 ======");
Console.WriteLine("========================");
Console.WriteLine();

Console.WriteLine("--- 25. Painel MVP (Most Valuable Player) ---");
int totalAbatesCla = 0;
int maiorNumeroAbates = -1;
string nomeMVP = "";

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"\nJogador {i}:");
    Console.Write("Nome: ");
    string nome1 = Console.ReadLine();

    Console.Write("Número de Abates (Kills): ");
    int abates = Convert.ToInt32(Console.ReadLine());

    totalAbatesCla += abates;

    // Verifica se o jogador atual é o que mais matou até agora
    if (abates > maiorNumeroAbates)
    {
        maiorNumeroAbates = abates;
        nomeMVP = nome1;
    }
}

Console.WriteLine("\n--- RELATÓRIO DO ROUND ---");
Console.WriteLine($"Somatório de Abates do Clã: {totalAbatesCla} Kills");
Console.WriteLine($"MVP da Rodada: {nomeMVP} com {maiorNumeroAbates} eliminações!");
    