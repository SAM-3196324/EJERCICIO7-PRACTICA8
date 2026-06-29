namespace EJERCICIO8_3196324
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Usamos directamente MainPage (TabbedPage) como ventana principal.
            // No se utiliza AppShell porque TabbedPage ya provee la navegación por pestañas.
            return new Window(new MainPage());
        }
    }
}
