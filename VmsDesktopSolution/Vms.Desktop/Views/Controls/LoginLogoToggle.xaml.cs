using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Vms.Desktop.Views.Controls
{
    public partial class LoginLogoToggle : UserControl
    {
        public static readonly DependencyProperty IsToggledProperty =
            DependencyProperty.Register("IsToggled", typeof(bool), typeof(LoginLogoToggle), 
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsToggledChanged));

        public bool IsToggled
        {
            get => (bool)GetValue(IsToggledProperty);
            set => SetValue(IsToggledProperty, value);
        }

        public static readonly DependencyProperty ToggleCommandProperty =
            DependencyProperty.Register("ToggleCommand", typeof(ICommand), typeof(LoginLogoToggle), new PropertyMetadata(null));

        public ICommand ToggleCommand
        {
            get => (ICommand)GetValue(ToggleCommandProperty);
            set => SetValue(ToggleCommandProperty, value);
        }

        public LoginLogoToggle()
        {
            InitializeComponent();
            this.Loaded += (s, e) => UpdateVisualState(false);
        }

        private void Toggle_Click(object sender, MouseButtonEventArgs e)
        {
            IsToggled = !IsToggled;
            ToggleCommand?.Execute(IsToggled);
        }

        private static void OnIsToggledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is LoginLogoToggle ctrl)
            {
                ctrl.UpdateVisualState(true);
            }
        }

        private void Track_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateVisualState(false);
        }

        private void UpdateVisualState(bool useAnimation)
        {
            // Calculate dynamic travel distance: InnerWidth - KnobWidth - Padding
            // InnerWidth = Track.ActualWidth - (BorderThickness * 2)
            double innerWidth = Math.Max(0, Track.ActualWidth - 10); 
            double travelDistance = Math.Max(0, innerWidth - SwitchKnob.Width - 16);
            
            double targetX = IsToggled ? travelDistance : 0;

            if (useAnimation)
            {
                DoubleAnimation anim = new DoubleAnimation(targetX, TimeSpan.FromMilliseconds(250))
                {
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
                };
                KnobTransform.BeginAnimation(TranslateTransform.XProperty, anim);
            }
            else
            {
                KnobTransform.BeginAnimation(TranslateTransform.XProperty, null);
                KnobTransform.X = targetX;
            }
        }
    }
}
