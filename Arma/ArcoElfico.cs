public class ArcoElfico : IArma
{
    public string Nome => "Arco Elfico";
    public int Dano => 12;
    public int CustoMana => 15;
    public TipoArma Tipo => TipoArma.Arco;
    public void Atacar(Personagem atacante, List<Personagem> alvos)
    {
        if(atacante.Mana < CustoMana)
            throw new Exception("Mana insuficiente para usar esta arma");
            
        if(atacante.Destreza < 8)
            throw new Exception("Destreza insuficiente para usar esta arma");

        atacante.Mana -= CustoMana;
        foreach (var alvo in alvos)
        {
            int danoFinal = CalcularDanoCritico();
            alvo.Vida -= danoFinal;
        }
    }
    
    public int CalcularDanoCritico()
    {
        if(new Random().Next(0, 100) < 15)
            return (int)(Dano * 1.5);
        return Dano;
    }
}
