public class CajadoArcano : IArma
{
    public string Nome => "Cajado Arcano";
    public int Dano => 8;
    public int CustoMana => 25;
    public TipoArma Tipo => TipoArma.Cajado;
    public void Atacar(Personagem atacante, List<Personagem> alvos)
    {
        if(atacante.Inteligencia < 12)
            throw new Exception("Inteligência insuficiente para usar esta arma");
        
        if(atacante.Mana < CustoMana)
            throw new Exception("Mana insuficiente para usar esta arma");

        // Cajado Arcano ataca um alvo por vez
        
        atacante.Mana -= CustoMana;
        foreach (var alvo in alvos)
        {
            int danoFinal = CalcularDanoCritico();
            alvo.Vida -= danoFinal;
            alvo.AdicionarStatusEffect(new Queimadura());
        }
    }
    
    public int CalcularDanoCritico()
    {
        if(new Random().Next(0, 100) < 20)
            return Dano * 2;
        return Dano;
    }
}
