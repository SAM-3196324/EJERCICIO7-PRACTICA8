namespace EJERCICIO8_3196324
{
    // TabbedPage que genera sus pestañas dinámicamente desde MonkeyDataModel.All.
    // No se crean páginas hijas manualmente; el DataTemplate las genera
    // una por cada elemento de la colección ItemsSource.
    public partial class MainPage : TabbedPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
    }
}
