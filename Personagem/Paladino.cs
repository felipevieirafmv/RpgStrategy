public class Paladino : Personagem
{
    public Paladino(string nome) : base(nome, 100, 100, 12, 12, 10, new List<TipoArma> { TipoArma.Espada, TipoArma.Cajado, TipoArma.Adaga }) { }
    
    public override void PassivaPorTurno()
    {
        this.Mana += 5;
    }

    public override void RecebeDano(int dano)
    {
        dano = (int)(dano * 0.85);
        Vida -= dano;
    }
}
