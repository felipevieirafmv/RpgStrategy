public interface IArma
{
    string Nome { get; }
    int Dano { get; }
    int CustoMana { get; }
    TipoArma Tipo { get; }
    void Atacar(Personagem atacante, List<Personagem> alvos);
    int CalcularDanoCritico();
}

public enum TipoArma
{
    Espada,
    Machado,
    Arco,
    Cajado,
    Adaga
}
