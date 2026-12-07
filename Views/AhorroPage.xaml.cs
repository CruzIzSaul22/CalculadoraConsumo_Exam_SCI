
using CalculadoraConsumo_Exam_SCI.ViewModels;

namespace CalculadoraConsumo_Exam_SCI.Views
{
    public partial class AhorroPage : ContentPage
    {
        public AhorroPage()
        {
            InitializeComponent();

            BindingContext = new AhorroViewModel();
        }
    }
}
