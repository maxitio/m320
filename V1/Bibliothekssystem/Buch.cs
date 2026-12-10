namespace Bibliothekssystem;

// Subklasse Buch erbt von Medium (in Java: extends Medium / super(...))
public class Buch : Medium
{
    private readonly string _autor;
    private readonly string _isbn;

    public Buch(string titel, int erscheinungsjahr, string inventarnummer, string autor, string isbn)
        : base(titel, erscheinungsjahr, inventarnummer)
    {
        _autor = autor;
        _isbn = isbn;
    }

    public string GetAutor() => _autor;
    public string GetIsbn() => _isbn;

    public override string Beschreibung()
    {
        return $"Buch: {base.Beschreibung()} | Autor: {_autor}, ISBN: {_isbn}";
    }
}
