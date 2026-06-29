namespace EJERCICIO8_3196324;

/// <summary>
/// Colección estática de monos utilizada como ItemsSource del TabbedPage.
/// Cada item genera automáticamente una pestaña mediante el DataTemplate.
/// </summary>
public static class MonkeyDataModel
{
    public static IReadOnlyList<Monkey> All { get; } = new List<Monkey>
    {
        new Monkey
        {
            Name     = "Chimpanzee",
            PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/43/Chimpanzee_seated_-_Houston_Zoo.jpg/320px-Chimpanzee_seated_-_Houston_Zoo.jpg",
            Family   = "Hominidae",
            Genus    = "Pan"
        },
        new Monkey
        {
            Name     = "Orangutan",
            PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/b/be/July_4_Bornean_Orangutan.jpg/320px-July_4_Bornean_Orangutan.jpg",
            Family   = "Hominidae",
            Genus    = "Pongo"
        },
        new Monkey
        {
            Name     = "Tamarin",
            PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/e/e9/Emperor_Tamarin_portrait2.jpg/320px-Emperor_Tamarin_portrait2.jpg",
            Family   = "Callitrichidae",
            Genus    = "Saguinus"
        },
        new Monkey
        {
            Name     = "Baboon",
            PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9a/Chacma_Baboon_Ngorongoro.jpg/320px-Chacma_Baboon_Ngorongoro.jpg",
            Family   = "Cercopithecidae",
            Genus    = "Papio"
        },
        new Monkey
        {
            Name     = "Capuchin",
            PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/40/Capuchin_Costa_Rica.jpg/320px-Capuchin_Costa_Rica.jpg",
            Family   = "Cebidae",
            Genus    = "Cebus"
        }
    };
}
