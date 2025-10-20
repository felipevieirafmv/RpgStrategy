public class Mago : Personagem
{
    public Mago(string nome) : base(nome, 70, 150, 5, 18, 7, new List<TipoArma> { TipoArma.Cajado, TipoArma.Adaga }) { }
    public override void PassivaPorTurno()
    {
        this.Mana += 10;
    }
    public override void RecebeDano(int dano)
    {
        Vida -= dano;
    }
}
