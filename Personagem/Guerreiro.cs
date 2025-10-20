public class Guerreiro : Personagem
{
    public Guerreiro(string nome) : base(nome, 120, 50, 15, 5, 8, new List<TipoArma> { TipoArma.Espada, TipoArma.Machado }) { }
    public override void PassivaPorTurno() { }

    public override void RecebeDano(int dano)
    {
        dano = (int)(dano * 0.8); // Pele Dura - reduz 20% do dano
        Vida -= dano;
    }
}
