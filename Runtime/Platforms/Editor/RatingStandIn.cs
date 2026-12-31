using RiseOn.Platform.Platforms.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiseOn.StoreReview.Platforms.Editor {
    /// <summary>StoreKit's rating card, measured on iOS 26, or Google Play's review sheet.</summary>
    internal sealed class RatingStandIn : PlatformStandIn {
        private const long ThanksTime = 2500;

        private int stars;
        private bool submitted;

        protected override Place Position => Look.IsIOS ? Place.Center : Place.Bottom;
        protected override Color Background => !Look.IsIOS ? Look.Page : Look.IsDark ? PlatformLook.Clear(.14f, .94f, .04f) : PlatformLook.Clear(1, .79f, .08f);
        protected override float Dim => Look.IsIOS ? Look.IsDark ? .4f : .2f : .6f;
        protected override void Back() { Close(); }
        protected override VisualElement Draw() => Look.IsIOS ? DrawApple() : DrawGoogle();

        private VisualElement DrawApple() {
            var title   = Text($"Enjoying {PlayerSettings.productName}?", 17, Look.Ink, true);
            var message = Text("Tap a star to rate it on the\nApp Store.", 17, Look.Muted);
            title.style.marginTop   = 20;
            message.style.marginTop = 6;
            var about = Column(GameIcon(64, 14), title, message);
            Pad(about, 14, 14);

            var rule = Line(Look.Rule);
            rule.style.marginLeft = rule.style.marginRight = 14;
            var row = Stars(44, 26, Look.Accent, stars == 0 ? Look.Accent : PlatformLook.Clear(Look.IsDark ? 1 : 0, .2f, .5f), stars == 0 ? StandInIcon.Mark.Star : StandInIcon.Mark.FilledStar);
            row.style.marginTop = row.style.marginBottom = 8;

            var card = Column(about, rule, row);
            Pad(card, 16, 16);
            if (stars == 0) {
                card.Add(Button("Not Now", 17, Look.Ink, IOSPill, 52, 26, Close));
                return card;
            }
            var cancel = Button("Cancel", 17, Look.Ink, IOSPill, 52, 26, Close);
            cancel.style.marginTop = 8;
            card.Add(Button("Submit", 17, Look.OnAccent, Look.Accent, 52, 26, Close));
            card.Add(cancel);
            return card;
        }

        private VisualElement DrawGoogle() {
            var brand = Row(new StandInIcon(StandInIcon.Mark.GooglePlay, 22), Text("Google Play", 17, Look.Muted));
            brand[1].style.marginLeft = 8;
            Pad(brand, 0, 14);
            var sheet = Column(brand, Line(Look.Rule));
            Pad(sheet, 24, 4);

            if (submitted) {
                var thanks = Column(new StandInIcon(StandInIcon.Mark.FilledStar, 44, Look.Accent), Text("Thanks for submitting a review!", 17, Look.Ink));
                thanks[1].style.marginTop = 16;
                thanks.style.alignItems   = Align.Center;
                Pad(thanks, 0, 36);
                sheet.Add(thanks);
                sheet.schedule.Execute(Close).ExecuteLater(ThanksTime);
                return sheet;
            }

            var names = Column(Text(PlayerSettings.productName, 17, Look.Ink), Text("Your review is public and includes your Google profile name and photo", 13, Look.Muted));
            names.style.marginLeft = 16;
            names.style.flexShrink = 1;
            names[1].style.marginTop = 4;
            var about = Row(GameIcon(48, 10), names);
            about.style.alignItems = Align.FlexStart;
            about.style.marginTop  = 20;
            var row = Stars(56, 32, Look.Accent, Look.Muted, StandInIcon.Mark.Star);
            row.style.marginTop = row.style.marginBottom = 16;
            sheet.Add(about);
            sheet.Add(row);

            if (stars > 0) {
                var field = Text("Public review", 15, Look.Muted);
                Pad(field, 14, 16);
                Round(field, 4, 4);
                Border(field, 1, Look.Rule);
                field.style.marginTop = 8;
                var optional = Text("(Optional) Tell others what you think", 13, Look.Muted);
                sheet.Add(optional);
                sheet.Add(field);
            }

            var cancel = Button(stars > 0 ? "Cancel" : "Not now", 15, Look.Accent, Color.clear, 44, 22, Close, Look.Rule);
            var submit = Button("Submit", 15, Look.OnAccent, Look.Accent, 44, 22, () => {
                submitted = true;
                Redraw();
            });
            submit.SetEnabled(stars > 0);
            submit.style.opacity = stars > 0 ? 1 : .4f;
            cancel.style.flexGrow  = submit.style.flexGrow  = 1;
            cancel.style.flexBasis = submit.style.flexBasis = 0;
            submit.style.marginLeft = 12;
            var buttons = Row(cancel, submit);
            buttons.style.marginTop = buttons.style.marginBottom = 16;
            sheet.Add(buttons);
            return sheet;
        }

        private VisualElement Stars(float width, float size, Color chosen, Color rest, StandInIcon.Mark restMark) {
            var row = Row();
            row.style.justifyContent = Justify.Center;
            for (var i = 1; i <= 5; i++) {
                var star = i;
                var on   = star <= stars;
                row.Add(IconButton(new StandInIcon(on ? StandInIcon.Mark.FilledStar : restMark, size, on ? chosen : rest), () => {
                    stars = star;
                    Redraw();
                }, width));
            }
            return row;
        }
    }
}