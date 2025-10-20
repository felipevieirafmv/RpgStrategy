using System.Linq;

public class Batalha
{
    private List<Personagem> jogadores;
    private List<Personagem> inimigos;
    private int turnoAtual;

    public Batalha(List<Personagem> jogadores, List<Personagem> inimigos)
    {
        this.jogadores = jogadores;
        this.inimigos = inimigos;
        this.turnoAtual = 1;
    }

    public void IniciarBatalha()
    {
        Console.WriteLine("=== BATALHA INICIADA ===");
        Console.WriteLine($"Jogadores: {string.Join(", ", jogadores.Select(p => p.Nome))}");
        Console.WriteLine($"Inimigos: {string.Join(", ", inimigos.Select(p => p.Nome))}");
        Console.WriteLine();

        while (!BatalhaTerminou())
        {
            ExecutarTurno();
            turnoAtual++;
        }

        MostrarResultado();
    }

    private void ExecutarTurno()
    {
        Console.WriteLine($"--- TURNO {turnoAtual} ---");
        
        // Processar efeitos de status de todos os personagens
        foreach (var personagem in jogadores.Concat(inimigos))
        {
            personagem.ProcessarStatusEffects();
            personagem.PassivaPorTurno();
        }

        // Jogadores atacam
        foreach (var jogador in jogadores.Where(p => p.Vida > 0))
        {
            if (jogador.EstaAtordoado())
            {
                Console.WriteLine($"{jogador.Nome} está atordoado e perdeu o turno!");
                continue;
            }

            var inimigosVivos = inimigos.Where(i => i.Vida > 0).ToList();
            if (inimigosVivos.Any())
            {
                var alvo = inimigosVivos.First(); // Ataca o primeiro inimigo vivo
                Console.WriteLine($"{jogador.Nome} ataca {alvo.Nome}!");
                jogador.Atacar(new List<Personagem> { alvo });
                Console.WriteLine($"{alvo.Nome} tem {alvo.Vida} de vida restante.");
            }
        }

        // Inimigos atacam
        foreach (var inimigo in inimigos.Where(i => i.Vida > 0))
        {
            if (inimigo.EstaAtordoado())
            {
                Console.WriteLine($"{inimigo.Nome} está atordoado e perdeu o turno!");
                continue;
            }

            var jogadoresVivos = jogadores.Where(j => j.Vida > 0).ToList();
            if (jogadoresVivos.Any())
            {
                var alvo = jogadoresVivos.First(); // Ataca o primeiro jogador vivo
                Console.WriteLine($"{inimigo.Nome} ataca {alvo.Nome}!");
                inimigo.Atacar(new List<Personagem> { alvo });
                Console.WriteLine($"{alvo.Nome} tem {alvo.Vida} de vida restante.");
            }
        }

        Console.WriteLine();
    }

    private bool BatalhaTerminou()
    {
        return !jogadores.Any(j => j.Vida > 0) || !inimigos.Any(i => i.Vida > 0);
    }

    private void MostrarResultado()
    {
        if (jogadores.Any(j => j.Vida > 0))
        {
            Console.WriteLine("🎉 VITÓRIA! Os jogadores venceram!");
        }
        else
        {
            Console.WriteLine("💀 DERROTA! Todos os jogadores foram derrotados!");
        }

        Console.WriteLine("\n=== STATUS FINAL ===");
        foreach (var personagem in jogadores.Concat(inimigos))
        {
            Console.WriteLine($"{personagem.Nome}: {personagem.Vida} HP, {personagem.Mana} MP");
        }
    }

    public void TrocarArma(Personagem personagem, IArma novaArma)
    {
        if (jogadores.Contains(personagem))
        {
            personagem.EquiparArma(novaArma);
            Console.WriteLine($"{personagem.Nome} equipou {novaArma.Nome}!");
        }
        else
        {
            throw new Exception("Apenas jogadores podem trocar de arma durante a batalha!");
        }
    }
}
