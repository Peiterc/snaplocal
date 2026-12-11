namespace SnapLocal;

/// <summary>
/// A contagem da captura com atraso: um número pequeno onde a barra estava,
/// para a pessoa saber quanto tempo tem para abrir o menu ou trocar de janela.
/// Some antes da captura, então nunca sai no print. Um clique nela desiste.
/// </summary>
sealed class Countdown : Form
{
    private readonly Label number;
    private bool cancelled;

    private Countdown(Point center)
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96f, 96f);
        BackColor = Color.FromArgb(17, 24, 39);
        Size = new Size(64, 64);
        Opacity = 0.92;

        number = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            Font = new Font(SystemFonts.MessageBoxFont!.FontFamily, 22f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        number.Click += (_, _) => { cancelled = true; Close(); };
        Controls.Add(number);

        Location = new Point(center.X - Width / 2, center.Y - Height / 2);
    }

    // Aparece sem roubar o foco: a pessoa pode estar clicando em outra janela
    // justamente para deixá-la pronta para o print.
    protected override bool ShowWithoutActivation => true;

    /// <summary>
    /// Conta até zero e devolve false se a pessoa desistiu clicando no número.
    /// </summary>
    public static async Task<bool> RunAsync(int seconds, Point center)
    {
        using var countdown = new Countdown(center);
        countdown.Show();
        for (int left = seconds; left > 0; left--)
        {
            if (countdown.cancelled) return false;
            countdown.number.Text = left.ToString();
            await Task.Delay(1000);
        }
        if (countdown.cancelled) return false;
        countdown.Hide();
        return true;
    }
}
