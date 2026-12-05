using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace ServiceDesk.Views;

public class StatusBadge : TemplatedControl
{
    private string status = "";
    private TextBlock textBlock;

    public string Status
    {
        get
        {
            return status;
        }
        set
        {
            status = value;
            UpdateLook();
        }
    }

    private void UpdateLook()
    {
        if (status == "Принята")
        {
            Background = Brushes.Orange;
        }
        else if (status == "В работе")
        {
            Background = Brushes.DodgerBlue;
        }
        else if (status == "Готова")
        {
            Background = Brushes.Green;
        }
        else
        {
            Background = Brushes.Gray;
        }

        if (textBlock != null)
        {
            textBlock.Text = status;
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        textBlock = e.NameScope.Find<TextBlock>("PartText");
        UpdateLook();
    }
}