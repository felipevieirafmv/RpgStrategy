// Demonstração do Sistema de Combate com Strategy Pattern

Console.WriteLine("=== SISTEMA DE COMBATE RPG ===\n");

// Criando personagens
var guerreiro = new Guerreiro("Thorin");
var arqueiro = new Arqueiro("Legolas");
var mago = new Mago("Gandalf");
var paladino = new Paladino("Arthur");

// Criando armas
var espadaLonga = new EspadaLonga();
var arcoElfico = new ArcoElfico();
var cajadoArcano = new CajadoArcano();
var machadoGuerra = new MachadoGuerra();
var adagaSombria = new AdagaSombria();

// Equipando armas
guerreiro.EquiparArma(espadaLonga);
arqueiro.EquiparArma(arcoElfico);
mago.EquiparArma(cajadoArcano);
paladino.EquiparArma(adagaSombria);

Console.WriteLine("=== PERSONAGENS CRIADOS ===");
Console.WriteLine($"Guerreiro: {guerreiro.Vida} HP, {guerreiro.Mana} MP, Força: {guerreiro.Forca}");
Console.WriteLine($"Arqueiro: {arqueiro.Vida} HP, {arqueiro.Mana} MP, Destreza: {arqueiro.Destreza}");
Console.WriteLine($"Mago: {mago.Vida} HP, {mago.Mana} MP, Inteligência: {mago.Inteligencia}");
Console.WriteLine($"Paladino: {paladino.Vida} HP, {paladino.Mana} MP, Força: {paladino.Forca}, Inteligência: {paladino.Inteligencia}");
Console.WriteLine();

// Demonstração de ataques individuais
Console.WriteLine("=== DEMONSTRAÇÃO DE ATAQUES ===");

// Criando inimigos para teste
var orc = new Guerreiro("Orc");
var goblin = new Arqueiro("Goblin");
orc.EquiparArma(machadoGuerra);
goblin.EquiparArma(adagaSombria);

Console.WriteLine("Guerreiro ataca Orc com Espada Longa:");
guerreiro.Atacar(new List<Personagem> { orc });
Console.WriteLine($"Orc tem {orc.Vida} HP restante\n");

Console.WriteLine("Arqueiro ataca Goblin com Arco Elfico:");
arqueiro.Atacar(new List<Personagem> { goblin });
Console.WriteLine($"Goblin tem {goblin.Vida} HP restante\n");

Console.WriteLine("Mago ataca Orc com Cajado Arcano:");
mago.Atacar(new List<Personagem> { orc });
Console.WriteLine($"Orc tem {orc.Vida} HP restante\n");

// Demonstração de troca de arma
Console.WriteLine("=== TROCA DE ARMA ===");
Console.WriteLine("Paladino troca de Adaga Sombria para Espada Longa:");
paladino.EquiparArma(espadaLonga);
Console.WriteLine();

// Demonstração de batalha completa
Console.WriteLine("=== BATALHA COMPLETA ===");
var jogadores = new List<Personagem> { guerreiro, arqueiro, mago, paladino };
var inimigos = new List<Personagem> { orc, goblin };

var batalha = new Batalha(jogadores, inimigos);
batalha.IniciarBatalha();

Console.WriteLine("\n=== DEMONSTRAÇÃO DE EFEITOS ESPECIAIS ===");
Console.WriteLine("Espada Longa: 30% chance de Sangramento (5 dano por 3 turnos)");
Console.WriteLine("Arco Elfico: Chuva de Flechas (ataque em área)");
Console.WriteLine("Cajado Arcano: Bola de Fogo (sempre aplica Queimadura - 10 dano por 2 turnos)");
Console.WriteLine("Machado de Guerra: 25% chance de Atordoado (perde 1 turno)");
Console.WriteLine("Adaga Sombria: Ataque Furtivo (dano triplo se inimigo desprevenido)");

Console.WriteLine("\n=== SISTEMA DE CRÍTICO ===");
Console.WriteLine("Espada Longa: 10% chance de crítico 1.5x");
Console.WriteLine("Arco Elfico: 15% chance de crítico 1.5x");
Console.WriteLine("Cajado Arcano: 20% chance de crítico 2x");
Console.WriteLine("Machado de Guerra: 5% chance de crítico 2.5x");
Console.WriteLine("Adaga Sombria: 25% chance de crítico 1.5x");

Console.WriteLine("\n=== HABILIDADES PASSIVAS ===");
Console.WriteLine("Guerreiro: Pele Dura (reduz 20% do dano)");
Console.WriteLine("Arqueiro: Esquiva (25% chance de evitar dano)");
Console.WriteLine("Mago: Regeneração de Mana (+10 MP por turno)");
Console.WriteLine("Paladino: Pele Abençoada (reduz 15% do dano) + Regeneração de Mana (+5 MP por turno)");

Console.WriteLine("\nPressione qualquer tecla para sair...");
Console.ReadKey();