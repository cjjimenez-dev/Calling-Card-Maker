using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using Calling_Card_Generator.Models;

namespace Calling_Card_Generator.Services
{
    public static class TemplateService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public static string ImageFileToBase64(string filePath)
        {
            if (!File.Exists(filePath)) return string.Empty;
            byte[] bytes = File.ReadAllBytes(filePath);
            return Convert.ToBase64String(bytes);
        }

        public static void SaveTemplate(CardTemplate template, string filePath)
        {
            string json = JsonSerializer.Serialize(template, JsonOptions);
            File.WriteAllText(filePath, json);
        }

        public static CardTemplate? LoadTemplate(string filePath)
        {
            if (!File.Exists(filePath)) return null;
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<CardTemplate>(json, JsonOptions);
        }

        public static CardTemplate CreateVantageLandscapeTemplate(string baseDir)
        {
            var template = new CardTemplate
            {
                Name = "Vantage Consulting - Landscape",
                Orientation = CardOrientation.Landscape,
                WidthInches = 3.5,
                HeightInches = 2.0
            };

            // 3.5" x 2.0" in WPF units: 336 x 192
            string logoPath = Path.Combine(baseDir, "Assets", "vantage_logo.png");
            string buildingPath = Path.Combine(baseDir, "Assets", "building_original.png");
            string logoBase64 = File.Exists(logoPath) ? ImageFileToBase64(logoPath) : string.Empty;
            string buildingBase64 = File.Exists(buildingPath) ? ImageFileToBase64(buildingPath) : string.Empty;

            template.Front.BackgroundColor = "#FFFFFF";

            // Lively Top Dual-Tone Accent Bar
            template.Front.Elements.Add(new ShapeElement
            {
                X = 0, Y = 0, Width = 336, Height = 4,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0B1D4B", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });
            template.Front.Elements.Add(new ShapeElement
            {
                X = 0, Y = 4, Width = 210, Height = 2,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#2563EB", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });
            template.Front.Elements.Add(new ShapeElement
            {
                X = 210, Y = 4, Width = 126, Height = 2,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#38BDF8", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });

            // Left Vertical Accent Bar beside Name & Title
            template.Front.Elements.Add(new ShapeElement
            {
                X = 12, Y = 30, Width = 3, Height = 50, CornerRadius = 1.5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#2563EB", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 1
            });

            // Soft Contact Info Backdrop Card
            template.Front.Elements.Add(new ShapeElement
            {
                X = 12, Y = 86, Width = 166, Height = 44, CornerRadius = 4,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#F8FAFC", StrokeColor = "#E2E8F0", StrokeThickness = 0.7, ZIndex = 1
            });

            // Bottom Accent Bar
            template.Front.Elements.Add(new ShapeElement
            {
                X = 0, Y = 188, Width = 336, Height = 4,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0B1D4B", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 8
            });

            // Logo Top Right
            if (!string.IsNullOrEmpty(logoBase64))
            {
                template.Front.Elements.Add(new ImageElement
                {
                    X = 175,
                    Y = 12,
                    Width = 145,
                    Height = 36,
                    ImageBase64 = logoBase64,
                    ImagePath = logoPath,
                    ZIndex = 2
                });
            }

            // Address below logo
            template.Front.Elements.Add(new TextElement
            {
                X = 170,
                Y = 48,
                Width = 155,
                Height = 50,
                Text = "Unit 1705 West Tower PSE Centre\nExchange Rd, Ortigas Centre, Pasig\nTel # 687-7492 to 94 / 687-7528\nwww.vcsi.biz",
                FontFamily = "Arial",
                FontSize = 6.2,
                TextColor = "#374151",
                Alignment = TextAlignment.Right,
                ZIndex = 2
            });

            // Person Name (Left Side)
            template.Front.Elements.Add(new TextElement
            {
                X = 20,
                Y = 30,
                Width = 150,
                Height = 22,
                Text = "Alex Zarate Wong",
                FontFamily = "Arial",
                FontSize = 13,
                IsBold = true,
                TextColor = "#0F265C",
                Alignment = TextAlignment.Left,
                ZIndex = 3
            });

            template.Front.Elements.Add(new TextElement
            {
                X = 20,
                Y = 52,
                Width = 150,
                Height = 15,
                Text = "Applications Solution Manager",
                FontFamily = "Arial",
                FontSize = 7.5,
                IsBold = true,
                TextColor = "#1E3A8A",
                Alignment = TextAlignment.Left,
                ZIndex = 4
            });

            template.Front.Elements.Add(new TextElement
            {
                X = 20,
                Y = 67,
                Width = 150,
                Height = 14,
                Text = "ETP Department",
                FontFamily = "Segoe UI",
                FontSize = 7.5,
                TextColor = "#4B5563",
                Alignment = TextAlignment.Left,
                ZIndex = 5
            });

            // Contact
            template.Front.Elements.Add(new TextElement
            {
                X = 18,
                Y = 91,
                Width = 156,
                Height = 36,
                Text = "+632 9228173767 / +632 9157535227\nalexzwong@vcsi.biz\nalexzwong@yahoo.com",
                FontFamily = "Arial",
                FontSize = 6.9,
                TextColor = "#1F2937",
                Alignment = TextAlignment.Left,
                ZIndex = 6
            });

            // Bottom Building Graphic
            if (!string.IsNullOrEmpty(buildingBase64))
            {
                template.Front.Elements.Add(new ImageElement
                {
                    X = 180,
                    Y = 100,
                    Width = 156,
                    Height = 92,
                    ImageBase64 = buildingBase64,
                    ImagePath = buildingPath,
                    Stretch = System.Windows.Media.Stretch.UniformToFill,
                    Opacity = 0.9,
                    ZIndex = 7
                });
            }

            // BACK SIDE: Landscape (Lively corporate design with 5 Software/POS Solutions & QR)
            template.Back.BackgroundColor = "#FFFFFF";

            // Top Dual-Tone Accent Bar
            template.Back.Elements.Add(new ShapeElement
            {
                X = 0, Y = 0, Width = 336, Height = 4,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0B1D4B", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });
            template.Back.Elements.Add(new ShapeElement
            {
                X = 0, Y = 4, Width = 210, Height = 2,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#2563EB", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });
            template.Back.Elements.Add(new ShapeElement
            {
                X = 210, Y = 4, Width = 126, Height = 2,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#38BDF8", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });

            if (!string.IsNullOrEmpty(logoBase64))
            {
                template.Back.Elements.Add(new ImageElement
                {
                    X = 92, Y = 12, Width = 152, Height = 38,
                    ImageBase64 = logoBase64, ImagePath = logoPath, ZIndex = 1
                });
            }

            template.Back.Elements.Add(new TextElement
            {
                X = 30, Y = 51, Width = 276, Height = 15,
                Text = "\"an end to end solutions provider\"",
                FontFamily = "Segoe UI", FontSize = 8.5, IsItalic = true,
                TextColor = "#2563EB", Alignment = TextAlignment.Center, ZIndex = 2
            });

            // Left Solutions Showcase Card
            template.Back.Elements.Add(new ShapeElement
            {
                X = 14, Y = 71, Width = 224, Height = 107, CornerRadius = 6,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#FFFFFF", StrokeColor = "#CBD5E1", StrokeThickness = 0.8, ZIndex = 2
            });
            template.Back.Elements.Add(new ShapeElement
            {
                X = 14, Y = 71, Width = 224, Height = 3, CornerRadius = 1.5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#2563EB", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 3
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 22, Y = 77, Width = 208, Height = 12,
                Text = "OUR SOFTWARE & POS SOLUTIONS",
                FontFamily = "Segoe UI", FontSize = 6.3, IsBold = true,
                TextColor = "#0B1D4B", Alignment = TextAlignment.Left, ZIndex = 4
            });

            // Highlighted Flagship Cards: wBox Restaurant & QSOLVE
            template.Back.Elements.Add(new ShapeElement
            {
                X = 20, Y = 91, Width = 102, Height = 40, CornerRadius = 5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#FFFFFF", StrokeColor = "#2563EB", StrokeThickness = 1.2, ZIndex = 4
            });
            template.Back.Elements.Add(new ShapeElement
            {
                X = 20, Y = 91, Width = 102, Height = 3, CornerRadius = 1.5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#2563EB", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 5
            });

            template.Back.Elements.Add(new ShapeElement
            {
                X = 130, Y = 91, Width = 102, Height = 40, CornerRadius = 5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#FFFFFF", StrokeColor = "#2563EB", StrokeThickness = 1.2, ZIndex = 4
            });
            template.Back.Elements.Add(new ShapeElement
            {
                X = 130, Y = 91, Width = 102, Height = 3, CornerRadius = 1.5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#2563EB", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 5
            });

            string wboxPath = Path.Combine(baseDir, "Assets", "logo_wbox.png");
            string wboxBase64 = File.Exists(wboxPath) ? ImageFileToBase64(wboxPath) : string.Empty;
            if (!string.IsNullOrEmpty(wboxBase64))
            {
                template.Back.Elements.Add(new ImageElement
                {
                    X = 27, Y = 97, Width = 88, Height = 31,
                    ImageBase64 = wboxBase64, ImagePath = wboxPath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 6
                });
            }

            string qsolvePath = Path.Combine(baseDir, "Assets", "logo_qsolve.png");
            string qsolveBase64 = File.Exists(qsolvePath) ? ImageFileToBase64(qsolvePath) : string.Empty;
            if (!string.IsNullOrEmpty(qsolveBase64))
            {
                template.Back.Elements.Add(new ImageElement
                {
                    X = 135, Y = 104, Width = 92, Height = 15,
                    ImageBase64 = qsolveBase64, ImagePath = qsolvePath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 6
                });
            }

            // Supporting Solutions Row: Optimum Control, HotelKey, POSIFLEX
            string optCtrlPath = Path.Combine(baseDir, "Assets", "logo_optimum_control.png");
            string optCtrlBase64 = File.Exists(optCtrlPath) ? ImageFileToBase64(optCtrlPath) : string.Empty;
            if (!string.IsNullOrEmpty(optCtrlBase64))
            {
                template.Back.Elements.Add(new ImageElement
                {
                    X = 20, Y = 140, Width = 86, Height = 27,
                    ImageBase64 = optCtrlBase64, ImagePath = optCtrlPath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 7
                });
            }

            string hotelKeyPath = Path.Combine(baseDir, "Assets", "logo_hotelkey.png");
            string hotelKeyBase64 = File.Exists(hotelKeyPath) ? ImageFileToBase64(hotelKeyPath) : string.Empty;
            if (!string.IsNullOrEmpty(hotelKeyBase64))
            {
                template.Back.Elements.Add(new ImageElement
                {
                    X = 113, Y = 146, Width = 60, Height = 15,
                    ImageBase64 = hotelKeyBase64, ImagePath = hotelKeyPath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 7
                });
            }

            string posiflexPath = Path.Combine(baseDir, "Assets", "logo_posiflex.png");
            string posiflexBase64 = File.Exists(posiflexPath) ? ImageFileToBase64(posiflexPath) : string.Empty;
            if (!string.IsNullOrEmpty(posiflexBase64))
            {
                template.Back.Elements.Add(new ImageElement
                {
                    X = 179, Y = 148, Width = 53, Height = 11,
                    ImageBase64 = posiflexBase64, ImagePath = posiflexPath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 7
                });
            }

            // Right QR Card
            template.Back.Elements.Add(new ShapeElement
            {
                X = 246, Y = 71, Width = 76, Height = 107, CornerRadius = 6,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#F0F7FF", StrokeColor = "#BFDBFE", StrokeThickness = 0.8, ZIndex = 2
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 248, Y = 77, Width = 72, Height = 11,
                Text = "SCAN TO VISIT",
                FontFamily = "Segoe UI", FontSize = 5.8, IsBold = true,
                TextColor = "#2563EB", Alignment = TextAlignment.Center, ZIndex = 3
            });
            template.Back.Elements.Add(new QrCodeElement
            {
                X = 256, Y = 90, Width = 56, Height = 56,
                QrContent = "https://www.vcsi.biz",
                DarkColor = "#0B1D4B", LightColor = "#FFFFFF", IncludeQuietZone = false, ZIndex = 4
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 246, Y = 153, Width = 76, Height = 15,
                Text = "www.vcsi.biz",
                FontFamily = "Segoe UI", FontSize = 7.8, IsBold = true,
                TextColor = "#0B1D4B", Alignment = TextAlignment.Center, ZIndex = 5
            });

            // Bottom Accent Bar
            template.Back.Elements.Add(new ShapeElement
            {
                X = 0, Y = 188, Width = 336, Height = 4,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0B1D4B", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 10
            });

            return template;
        }

        public static CardTemplate CreateBcsLandscapeTemplate(string baseDir)
        {
            var template = new CardTemplate
            {
                Name = "BCS Systems & Technologies",
                Orientation = CardOrientation.Landscape,
                WidthInches = 3.5,
                HeightInches = 2.0
            };

            string bcsLogoPath = Path.Combine(baseDir, "Assets", "bcs_logo.png");
            string bcsLogoBase64 = File.Exists(bcsLogoPath) ? ImageFileToBase64(bcsLogoPath) : string.Empty;
            string posiflexPath = Path.Combine(baseDir, "Assets", "logo_posiflex.png");
            string posiflexBase64 = File.Exists(posiflexPath) ? ImageFileToBase64(posiflexPath) : string.Empty;

            // =====================================================================
            // FRONT SIDE: Modern Asymmetric Tech Split (White Left + Deep Navy Right)
            // =====================================================================
            template.Front.BackgroundColor = "#FFFFFF";

            // Top Royal-Blue Accent Bar (left area)
            template.Front.Elements.Add(new ShapeElement
            {
                X = 0, Y = 0, Width = 220, Height = 4,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0033A0", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });

            // Vibrant Cyan Vertical Split Stripe
            template.Front.Elements.Add(new ShapeElement
            {
                X = 220, Y = 0, Width = 4, Height = 192,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0EA5E9", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });

            // Right Deep-Navy Tech Panel
            template.Front.Elements.Add(new ShapeElement
            {
                X = 224, Y = 0, Width = 112, Height = 192,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#071A52", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });

            // BCS Logo Top Left
            if (!string.IsNullOrEmpty(bcsLogoBase64))
            {
                template.Front.Elements.Add(new ImageElement
                {
                    X = 14, Y = 12, Width = 58, Height = 31,
                    ImageBase64 = bcsLogoBase64, ImagePath = bcsLogoPath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 2
                });
            }

            // Company Name & Tagline beside Logo
            template.Front.Elements.Add(new TextElement
            {
                X = 76, Y = 14, Width = 138, Height = 16,
                Text = "Systems and Technologies Inc.",
                FontFamily = "Segoe UI", FontSize = 7.8, IsBold = true,
                TextColor = "#071A52", Alignment = TextAlignment.Left, ZIndex = 2
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 76, Y = 29, Width = 138, Height = 13,
                Text = "A Leading System Solution Provider",
                FontFamily = "Segoe UI", FontSize = 6.2, IsItalic = true,
                TextColor = "#0284C7", Alignment = TextAlignment.Left, ZIndex = 2
            });

            // Subtle Divider Line
            template.Front.Elements.Add(new ShapeElement
            {
                X = 14, Y = 48, Width = 196, Height = 1,
                ShapeKind = ShapeType.Line,
                StrokeColor = "#E2E8F0", StrokeThickness = 0.8, ZIndex = 1
            });

            // Editable Employee Name & Position
            template.Front.Elements.Add(new ShapeElement
            {
                X = 14, Y = 55, Width = 3, Height = 26, CornerRadius = 1.5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0EA5E9", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 2
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 22, Y = 54, Width = 188, Height = 16,
                Text = "Employee Full Name",
                FontFamily = "Segoe UI", FontSize = 10.5, IsBold = true,
                TextColor = "#071A52", Alignment = TextAlignment.Left, ZIndex = 3
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 22, Y = 70, Width = 188, Height = 12,
                Text = "Solutions Consultant",
                FontFamily = "Segoe UI", FontSize = 7.2, IsBold = true,
                TextColor = "#0284C7", Alignment = TextAlignment.Left, ZIndex = 3
            });

            // Contact Info Card (Soft Slate Tint)
            template.Front.Elements.Add(new ShapeElement
            {
                X = 14, Y = 89, Width = 196, Height = 90, CornerRadius = 5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#F8FAFC", StrokeColor = "#E2E8F0", StrokeThickness = 0.7, ZIndex = 1
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 20, Y = 94, Width = 186, Height = 82,
                Text = "15 Linaw St., Sta. Mesa Heights\nQuezon City, Philippines\nTel: (+632) 448-5128 to 30 & 34\n       (+632) 732-7089 / 712-4568\nFax: (+632) 712-6446\nMob: +63 9XX XXX XXXX\nEmail: name@bcssti.com",
                FontFamily = "Segoe UI", FontSize = 6.5,
                TextColor = "#1E293B", Alignment = TextAlignment.Left, ZIndex = 3
            });

            // Right Panel: Modern Corporate Tech Showcase (Geometric accents + BCS Badge + Key Pillars)
            template.Front.Elements.Add(new ShapeElement
            {
                X = 286, Y = -18, Width = 70, Height = 70,
                ShapeKind = ShapeType.Ellipse,
                FillColor = "#0F2B70", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 1
            });
            template.Front.Elements.Add(new ShapeElement
            {
                X = 228, Y = 152, Width = 58, Height = 58,
                ShapeKind = ShapeType.Ellipse,
                FillColor = "#0F2B70", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 1
            });
            template.Front.Elements.Add(new ShapeElement
            {
                X = 240, Y = 26, Width = 80, Height = 46, CornerRadius = 6,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#FFFFFF", StrokeColor = "#38BDF8", StrokeThickness = 1.0, ZIndex = 2
            });
            if (!string.IsNullOrEmpty(bcsLogoBase64))
            {
                template.Front.Elements.Add(new ImageElement
                {
                    X = 249, Y = 33, Width = 62, Height = 32,
                    ImageBase64 = bcsLogoBase64, ImagePath = bcsLogoPath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 3
                });
            }
            template.Front.Elements.Add(new ShapeElement
            {
                X = 256, Y = 81, Width = 48, Height = 2, CornerRadius = 1,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0EA5E9", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 3
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 230, Y = 89, Width = 100, Height = 13,
                Text = "TOTAL IT SOLUTIONS",
                FontFamily = "Segoe UI", FontSize = 6.2, IsBold = true,
                TextColor = "#38BDF8", Alignment = TextAlignment.Center, ZIndex = 3
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 230, Y = 105, Width = 100, Height = 42,
                Text = "ERP & Accounting\nRetail & F&B POS\nHardware & Security\nHRIS & Payroll",
                FontFamily = "Segoe UI", FontSize = 6.2,
                TextColor = "#E0F2FE", Alignment = TextAlignment.Center, ZIndex = 3
            });
            template.Front.Elements.Add(new ShapeElement
            {
                X = 250, Y = 152, Width = 60, Height = 1,
                ShapeKind = ShapeType.Line,
                StrokeColor = "#1E40AF", StrokeThickness = 0.8, ZIndex = 3
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 230, Y = 158, Width = 100, Height = 15,
                Text = "www.bcssti.com",
                FontFamily = "Segoe UI", FontSize = 7.6, IsBold = true,
                TextColor = "#FFFFFF", Alignment = TextAlignment.Center, ZIndex = 3
            });
            template.Front.Elements.Add(new ShapeElement
            {
                X = 254, Y = 175, Width = 52, Height = 2, CornerRadius = 1,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0EA5E9", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 3
            });

            // =====================================================================
            // BACK SIDE: Structured Solutions & Hardware Grid (No HansaWorld; +PAR, iVend, AutoCount, Posiflex)
            // =====================================================================
            template.Back.BackgroundColor = "#FFFFFF";

            // Top Navy Header Bar + Cyan Underline
            template.Back.Elements.Add(new ShapeElement
            {
                X = 0, Y = 0, Width = 336, Height = 22,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#071A52", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });
            template.Back.Elements.Add(new ShapeElement
            {
                X = 0, Y = 22, Width = 336, Height = 2.5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0EA5E9", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 12, Y = 5, Width = 312, Height = 13,
                Text = "BCS SYSTEMS & TECHNOLOGIES INC.  •  SOLUTIONS & HARDWARE",
                FontFamily = "Segoe UI", FontSize = 6.8, IsBold = true,
                TextColor = "#FFFFFF", Alignment = TextAlignment.Center, ZIndex = 1
            });

            // Section 1: Software & Business Solutions Card (All 8 Real Brand Logos)
            template.Back.Elements.Add(new ShapeElement
            {
                X = 12, Y = 28, Width = 312, Height = 74, CornerRadius = 5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#F0F9FF", StrokeColor = "#BAE6FD", StrokeThickness = 0.8, ZIndex = 1
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 20, Y = 31, Width = 296, Height = 11,
                Text = "SOFTWARE & ENTERPRISE SOLUTIONS",
                FontFamily = "Segoe UI", FontSize = 6.0, IsBold = true,
                TextColor = "#0369A1", Alignment = TextAlignment.Left, ZIndex = 2
            });

            // Row 1 (Highlighted Featured 4): QnE | PAR | iVendRetail | AutoCount
            var row1Items = new (string File, double ImgW, double ImgH, string FillColor)[]
            {
                ("logo_qne.png", 44, 21, "#FFFFFF"),
                ("logo_par.png", 46, 21, "#FFFFFF"),
                ("logo_ivend.png", 58, 22, "#144274"),
                ("logo_autocount.png", 36, 22, "#FFFFFF")
            };
            for (int i = 0; i < row1Items.Length; i++)
            {
                double px = 18 + i * 76;
                var it = row1Items[i];
                template.Back.Elements.Add(new ShapeElement
                {
                    X = px, Y = 43, Width = 72, Height = 28, CornerRadius = 4,
                    ShapeKind = ShapeType.Rectangle,
                    FillColor = it.FillColor, StrokeColor = "#2563EB", StrokeThickness = 1.2, ZIndex = 2
                });
                template.Back.Elements.Add(new ShapeElement
                {
                    X = px, Y = 43, Width = 72, Height = 2.5, CornerRadius = 1.25,
                    ShapeKind = ShapeType.Rectangle,
                    FillColor = "#2563EB", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 3
                });
                string p = Path.Combine(baseDir, "Assets", it.File);
                string b64 = File.Exists(p) ? ImageFileToBase64(p) : string.Empty;
                if (!string.IsNullOrEmpty(b64))
                {
                    template.Back.Elements.Add(new ImageElement
                    {
                        X = px + (72 - it.ImgW) / 2.0,
                        Y = 45.5 + (25.5 - it.ImgH) / 2.0,
                        Width = it.ImgW,
                        Height = it.ImgH,
                        ImageBase64 = b64,
                        ImagePath = p,
                        Stretch = System.Windows.Media.Stretch.Uniform,
                        ZIndex = 4
                    });
                }
            }

            // Row 2 (Supporting 5): MYOB | MY Enterprise | PAYROLL one | picoPOS | POSIFLEX
            var row2Items = new (string File, double ImgW, double ImgH, string BorderColor)[]
            {
                ("logo_myob.png", 40, 18, "#CBD5E1"),
                ("logo_my_enterprise.png", 44, 18, "#CBD5E1"),
                ("logo_payroll1.png", 19, 19, "#CBD5E1"),
                ("logo_picopos.png", 48, 17, "#CBD5E1"),
                ("logo_posiflex.png", 50, 11, "#E60012")
            };
            for (int i = 0; i < row2Items.Length; i++)
            {
                double px = 18 + i * 60.75;
                var it = row2Items[i];
                template.Back.Elements.Add(new ShapeElement
                {
                    X = px, Y = 75, Width = 57, Height = 22, CornerRadius = 3,
                    ShapeKind = ShapeType.Rectangle,
                    FillColor = "#FFFFFF", StrokeColor = it.BorderColor, StrokeThickness = 0.7, ZIndex = 2
                });
                string p = Path.Combine(baseDir, "Assets", it.File);
                string b64 = File.Exists(p) ? ImageFileToBase64(p) : string.Empty;
                if (!string.IsNullOrEmpty(b64))
                {
                    template.Back.Elements.Add(new ImageElement
                    {
                        X = px + (57 - it.ImgW) / 2.0,
                        Y = 75 + (22 - it.ImgH) / 2.0,
                        Width = it.ImgW,
                        Height = it.ImgH,
                        ImageBase64 = b64,
                        ImagePath = p,
                        Stretch = System.Windows.Media.Stretch.Uniform,
                        ZIndex = 3
                    });
                }
            }

            // Section 2: Hardware, POS & Security Peripherals Card (Left) + QR Code Card (Right)
            template.Back.Elements.Add(new ShapeElement
            {
                X = 12, Y = 106, Width = 244, Height = 56, CornerRadius = 5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#FFFFFF", StrokeColor = "#CBD5E1", StrokeThickness = 0.8, ZIndex = 1
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 19, Y = 109, Width = 230, Height = 11,
                Text = "POS HARDWARE, PERIPHERALS & SECURITY",
                FontFamily = "Segoe UI", FontSize = 6.0, IsBold = true,
                TextColor = "#071A52", Alignment = TextAlignment.Left, ZIndex = 2
            });

            template.Back.Elements.Add(new TextElement
            {
                X = 19, Y = 121, Width = 116, Height = 39,
                Text = "• POS Units & Posiflex Terminals\n• All-in-One Mobile Solution\n• YOUJIE Barcode Scanners\n• Barcode & ID Card Printers",
                FontFamily = "Segoe UI", FontSize = 5.6,
                TextColor = "#1E293B", Alignment = TextAlignment.Left, ZIndex = 2
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 137, Y = 121, Width = 116, Height = 39,
                Text = "• Price Verifiers & Paging\n• CCTV & Surveillance Systems\n• Biometric & ID Systems\n• Ribbons, Covers & Thermal Paper",
                FontFamily = "Segoe UI", FontSize = 5.6,
                TextColor = "#1E293B", Alignment = TextAlignment.Left, ZIndex = 2
            });

            // Right QR Code Card on Back Side
            template.Back.Elements.Add(new ShapeElement
            {
                X = 262, Y = 106, Width = 62, Height = 56, CornerRadius = 5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#F0F9FF", StrokeColor = "#0EA5E9", StrokeThickness = 0.9, ZIndex = 1
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 264, Y = 108, Width = 58, Height = 9,
                Text = "SCAN ME",
                FontFamily = "Segoe UI", FontSize = 5.2, IsBold = true,
                TextColor = "#0369A1", Alignment = TextAlignment.Center, ZIndex = 2
            });
            template.Back.Elements.Add(new QrCodeElement
            {
                X = 275, Y = 117, Width = 36, Height = 36,
                QrContent = "https://www.bcssti.com",
                DarkColor = "#071A52", LightColor = "#FFFFFF", IncludeQuietZone = false, ZIndex = 3
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 263, Y = 153.5, Width = 60, Height = 8,
                Text = "www.bcssti.com",
                FontFamily = "Segoe UI", FontSize = 4.9, IsBold = true,
                TextColor = "#071A52", Alignment = TextAlignment.Center, ZIndex = 2
            });

            // Bottom Supplies Footer Bar
            template.Back.Elements.Add(new ShapeElement
            {
                X = 0, Y = 166, Width = 336, Height = 26,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#071A52", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 2
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 8, Y = 170, Width = 320, Height = 20,
                Text = "COVER FOR POS, COMPUTER & OTHER MACHINES  •  CONTINUOUS & PRE-PRINTED FORMS\nPOS RIBBON  •  POS RECEIPT PAPERS  •  THERMAL PAPERS",
                FontFamily = "Segoe UI", FontSize = 5.4, IsBold = true,
                TextColor = "#E0F2FE", Alignment = TextAlignment.Center, ZIndex = 3
            });

            return template;
        }

        public static CardTemplate CreateHeritageLandscapeTemplate(string baseDir)
        {
            var template = new CardTemplate
            {
                Name = "Heritage Multi-Office Products",
                Orientation = CardOrientation.Landscape,
                WidthInches = 3.5,
                HeightInches = 2.0
            };

            string emblemPath = Path.Combine(baseDir, "Assets", "heritage_emblem.png");
            string emblemBase64 = File.Exists(emblemPath) ? ImageFileToBase64(emblemPath) : string.Empty;
            string posiflexPath = Path.Combine(baseDir, "Assets", "logo_posiflex.png");
            string posiflexBase64 = File.Exists(posiflexPath) ? ImageFileToBase64(posiflexPath) : string.Empty;
            string prestigePath = Path.Combine(baseDir, "Assets", "logo_prestige.png");
            string prestigeBase64 = File.Exists(prestigePath) ? ImageFileToBase64(prestigePath) : string.Empty;

            // =====================================================================
            // FRONT SIDE: Royal-Blue Heritage Banner + Two-Column Info + Partner Strip
            // =====================================================================
            template.Front.BackgroundColor = "#FFFFFF";

            // Top Royal-Blue Banner + Bright Blue Accent Line
            template.Front.Elements.Add(new ShapeElement
            {
                X = 0, Y = 0, Width = 336, Height = 30,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0F2C7E", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });
            template.Front.Elements.Add(new ShapeElement
            {
                X = 0, Y = 30, Width = 336, Height = 2.5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#3B82F6", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });

            // Circular "H" Emblem overlapping Banner Left
            if (!string.IsNullOrEmpty(emblemBase64))
            {
                template.Front.Elements.Add(new ImageElement
                {
                    X = 12, Y = 3, Width = 34, Height = 34,
                    ImageBase64 = emblemBase64, ImagePath = emblemPath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 3
                });
            }

            // Company Name in Banner
            template.Front.Elements.Add(new TextElement
            {
                X = 52, Y = 7, Width = 274, Height = 20,
                Text = "Heritage Multi-Office Products, Inc.",
                FontFamily = "Georgia", FontSize = 11.2, IsBold = true, IsItalic = true,
                TextColor = "#FFFFFF", Alignment = TextAlignment.Left, ZIndex = 2
            });

            // Left Side: Employee Name & Direct Contact
            template.Front.Elements.Add(new ShapeElement
            {
                X = 14, Y = 46, Width = 3, Height = 36, CornerRadius = 1.5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0F2C7E", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 2
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 22, Y = 45, Width = 142, Height = 17,
                Text = "HANZEL PEREZ",
                FontFamily = "Segoe UI", FontSize = 11.0, IsBold = true,
                TextColor = "#0F2C7E", Alignment = TextAlignment.Left, ZIndex = 2
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 22, Y = 64, Width = 142, Height = 34,
                Text = "Tel. No.: (+632) 448 51 33\nEmail: purchasing@hmopi.net\nWebsite: www.hmopi.net",
                FontFamily = "Segoe UI", FontSize = 6.7,
                TextColor = "#1E293B", Alignment = TextAlignment.Left, ZIndex = 2
            });

            // Right Side: Soft Tinted Office Card (Manila & Cebu Offices)
            template.Front.Elements.Add(new ShapeElement
            {
                X = 170, Y = 38, Width = 154, Height = 100, CornerRadius = 5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#F8FAFC", StrokeColor = "#CBD5E1", StrokeThickness = 0.7, ZIndex = 1
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 176, Y = 42, Width = 142, Height = 11,
                Text = "MANILA OFFICE",
                FontFamily = "Segoe UI", FontSize = 6.3, IsBold = true,
                TextColor = "#0F2C7E", Alignment = TextAlignment.Center, ZIndex = 2
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 174, Y = 53, Width = 146, Height = 48,
                Text = "13 Linaw St. Sta. Mesa Heights,\nQuezon City, Philippines\nTel. No.: (+632) 4485128 to 30\n(+632) 712 4568; (+632) 712 2632\nFax No.: (632) 712 6446",
                FontFamily = "Segoe UI", FontSize = 5.6,
                TextColor = "#334155", Alignment = TextAlignment.Center, ZIndex = 2
            });
            template.Front.Elements.Add(new ShapeElement
            {
                X = 184, Y = 103, Width = 126, Height = 1,
                ShapeKind = ShapeType.Line,
                StrokeColor = "#CBD5E1", StrokeThickness = 0.6, ZIndex = 2
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 176, Y = 106, Width = 142, Height = 11,
                Text = "CEBU OFFICE",
                FontFamily = "Segoe UI", FontSize = 6.3, IsBold = true,
                TextColor = "#0F2C7E", Alignment = TextAlignment.Center, ZIndex = 2
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 174, Y = 117, Width = 146, Height = 20,
                Text = "Tel. Nos.: +63 (032) 266 7279\n+63 (032) 266 732",
                FontFamily = "Segoe UI", FontSize = 5.6,
                TextColor = "#334155", Alignment = TextAlignment.Center, ZIndex = 2
            });

            // Bottom Divider + 3-Column Brand Partner Strip
            template.Front.Elements.Add(new ShapeElement
            {
                X = 12, Y = 144, Width = 312, Height = 1,
                ShapeKind = ShapeType.Line,
                StrokeColor = "#0F2C7E", StrokeThickness = 0.9, ZIndex = 2
            });

            // Col 1: POSIFLEX
            if (!string.IsNullOrEmpty(posiflexBase64))
            {
                template.Front.Elements.Add(new ImageElement
                {
                    X = 16, Y = 151, Width = 78, Height = 16,
                    ImageBase64 = posiflexBase64, ImagePath = posiflexPath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 2
                });
            }
            template.Front.Elements.Add(new TextElement
            {
                X = 12, Y = 169, Width = 88, Height = 16,
                Text = "POS TERMINAL & ACCESSORIES",
                FontFamily = "Segoe UI", FontSize = 4.6, IsBold = true,
                TextColor = "#DC2626", Alignment = TextAlignment.Center, ZIndex = 2
            });

            // Col 2: Philippines Authorized Distributor - Buzzer & Paging System
            template.Front.Elements.Add(new ShapeElement
            {
                X = 106, Y = 149, Width = 106, Height = 36, CornerRadius = 4,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#EFF6FF", StrokeColor = "#BFDBFE", StrokeThickness = 0.6, ZIndex = 1
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 108, Y = 152, Width = 102, Height = 11,
                Text = "Philippines Authorized Distributor:",
                FontFamily = "Segoe UI", FontSize = 4.8, IsBold = true,
                TextColor = "#1E40AF", Alignment = TextAlignment.Center, ZIndex = 2
            });
            template.Front.Elements.Add(new TextElement
            {
                X = 108, Y = 164, Width = 102, Height = 18,
                Text = "Wireless Buzzer &\nPaging System",
                FontFamily = "Segoe UI", FontSize = 6.2, IsBold = true,
                TextColor = "#0F2C7E", Alignment = TextAlignment.Center, ZIndex = 2
            });

            // Col 3: Prestige®
            if (!string.IsNullOrEmpty(prestigeBase64))
            {
                template.Front.Elements.Add(new ImageElement
                {
                    X = 240, Y = 147, Width = 58, Height = 23,
                    ImageBase64 = prestigeBase64, ImagePath = prestigePath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 2
                });
            }
            template.Front.Elements.Add(new TextElement
            {
                X = 216, Y = 171, Width = 108, Height = 17,
                Text = "WOOD FLOORING, OFFICE FURNITURE,\nMODULAR PARTITION, BLINDS & STATIONERY",
                FontFamily = "Segoe UI", FontSize = 4.1, IsBold = true,
                TextColor = "#0F2C7E", Alignment = TextAlignment.Center, ZIndex = 2
            });

            // =====================================================================
            // BACK SIDE: Clean Corporate Showcase + QR Code for www.hmopi.net
            // =====================================================================
            template.Back.BackgroundColor = "#FFFFFF";

            // Top & Bottom Royal-Blue Accent Bars
            template.Back.Elements.Add(new ShapeElement
            {
                X = 0, Y = 0, Width = 336, Height = 5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0F2C7E", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });
            template.Back.Elements.Add(new ShapeElement
            {
                X = 0, Y = 5, Width = 336, Height = 2,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#3B82F6", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });
            template.Back.Elements.Add(new ShapeElement
            {
                X = 0, Y = 187, Width = 336, Height = 5,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0F2C7E", StrokeColor = "Transparent", StrokeThickness = 0, ZIndex = 0
            });

            // Centered Heritage Emblem + Company Name
            if (!string.IsNullOrEmpty(emblemBase64))
            {
                template.Back.Elements.Add(new ImageElement
                {
                    X = 34, Y = 14, Width = 36, Height = 36,
                    ImageBase64 = emblemBase64, ImagePath = emblemPath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 2
                });
            }
            template.Back.Elements.Add(new TextElement
            {
                X = 76, Y = 18, Width = 240, Height = 18,
                Text = "Heritage Multi-Office Products, Inc.",
                FontFamily = "Georgia", FontSize = 11.0, IsBold = true, IsItalic = true,
                TextColor = "#0F2C7E", Alignment = TextAlignment.Left, ZIndex = 2
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 76, Y = 36, Width = 240, Height = 13,
                Text = "POS Systems  •  Paging Solutions  •  Office Interiors & Supplies",
                FontFamily = "Segoe UI", FontSize = 6.5, IsBold = true,
                TextColor = "#3B82F6", Alignment = TextAlignment.Left, ZIndex = 2
            });

            // Left Showcase Cards (POSIFLEX, Prestige, Paging)
            template.Back.Elements.Add(new ShapeElement
            {
                X = 14, Y = 58, Width = 224, Height = 118, CornerRadius = 6,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#F8FAFC", StrokeColor = "#CBD5E1", StrokeThickness = 0.8, ZIndex = 1
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 22, Y = 63, Width = 208, Height = 12,
                Text = "FEATURED BRANDS & SOLUTIONS",
                FontFamily = "Segoe UI", FontSize = 6.2, IsBold = true,
                TextColor = "#0F2C7E", Alignment = TextAlignment.Left, ZIndex = 2
            });

            // Card 1: POSIFLEX
            template.Back.Elements.Add(new ShapeElement
            {
                X = 20, Y = 78, Width = 102, Height = 44, CornerRadius = 4,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#FFFFFF", StrokeColor = "#E60012", StrokeThickness = 0.9, ZIndex = 2
            });
            if (!string.IsNullOrEmpty(posiflexBase64))
            {
                template.Back.Elements.Add(new ImageElement
                {
                    X = 28, Y = 85, Width = 86, Height = 18,
                    ImageBase64 = posiflexBase64, ImagePath = posiflexPath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 3
                });
            }
            template.Back.Elements.Add(new TextElement
            {
                X = 22, Y = 107, Width = 98, Height = 12,
                Text = "POS Terminal & Accessories",
                FontFamily = "Segoe UI", FontSize = 5.4, IsBold = true,
                TextColor = "#475569", Alignment = TextAlignment.Center, ZIndex = 3
            });

            // Card 2: Prestige®
            template.Back.Elements.Add(new ShapeElement
            {
                X = 130, Y = 78, Width = 102, Height = 44, CornerRadius = 4,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#FFFFFF", StrokeColor = "#0F2C7E", StrokeThickness = 0.9, ZIndex = 2
            });
            if (!string.IsNullOrEmpty(prestigeBase64))
            {
                template.Back.Elements.Add(new ImageElement
                {
                    X = 148, Y = 81, Width = 66, Height = 26,
                    ImageBase64 = prestigeBase64, ImagePath = prestigePath,
                    Stretch = System.Windows.Media.Stretch.Uniform, ZIndex = 3
                });
            }
            template.Back.Elements.Add(new TextElement
            {
                X = 132, Y = 108, Width = 98, Height = 12,
                Text = "Flooring, Furniture & Blinds",
                FontFamily = "Segoe UI", FontSize = 5.4, IsBold = true,
                TextColor = "#475569", Alignment = TextAlignment.Center, ZIndex = 3
            });

            // Card 3: Wireless Buzzer & Paging System (Full width below)
            template.Back.Elements.Add(new ShapeElement
            {
                X = 20, Y = 128, Width = 212, Height = 40, CornerRadius = 4,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#0F2C7E", StrokeColor = "#3B82F6", StrokeThickness = 0.8, ZIndex = 2
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 26, Y = 133, Width = 200, Height = 12,
                Text = "PHILIPPINES AUTHORIZED DISTRIBUTOR",
                FontFamily = "Segoe UI", FontSize = 5.4, IsBold = true,
                TextColor = "#93C5FD", Alignment = TextAlignment.Center, ZIndex = 3
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 26, Y = 146, Width = 200, Height = 16,
                Text = "Wireless Buzzer & Paging Systems  •  Office Modular Partitions",
                FontFamily = "Segoe UI", FontSize = 6.2, IsBold = true,
                TextColor = "#FFFFFF", Alignment = TextAlignment.Center, ZIndex = 3
            });

            // Right QR Card
            template.Back.Elements.Add(new ShapeElement
            {
                X = 246, Y = 58, Width = 76, Height = 118, CornerRadius = 6,
                ShapeKind = ShapeType.Rectangle,
                FillColor = "#EFF6FF", StrokeColor = "#BFDBFE", StrokeThickness = 0.8, ZIndex = 1
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 248, Y = 66, Width = 72, Height = 12,
                Text = "SCAN TO VISIT",
                FontFamily = "Segoe UI", FontSize = 5.8, IsBold = true,
                TextColor = "#2563EB", Alignment = TextAlignment.Center, ZIndex = 2
            });
            template.Back.Elements.Add(new QrCodeElement
            {
                X = 256, Y = 82, Width = 56, Height = 56,
                QrContent = "https://www.hmopi.net",
                DarkColor = "#0F2C7E", LightColor = "#FFFFFF", IncludeQuietZone = false, ZIndex = 3
            });
            template.Back.Elements.Add(new TextElement
            {
                X = 246, Y = 146, Width = 76, Height = 16,
                Text = "www.hmopi.net",
                FontFamily = "Segoe UI", FontSize = 7.4, IsBold = true,
                TextColor = "#0F2C7E", Alignment = TextAlignment.Center, ZIndex = 3
            });

            return template;
        }

        public static CardTemplate CreateBlankTemplate(CardOrientation orientation = CardOrientation.Landscape)
        {
            double w = orientation == CardOrientation.Landscape ? 3.5 : 2.0;
            double h = orientation == CardOrientation.Landscape ? 2.0 : 3.5;

            var template = new CardTemplate
            {
                Name = $"Blank ({orientation})",
                Orientation = orientation,
                WidthInches = w,
                HeightInches = h
            };

            template.Front.BackgroundColor = "#FFFFFF";
            template.Back.BackgroundColor = "#F8FAFC";

            template.Front.Elements.Add(new TextElement
            {
                X = 20,
                Y = 20,
                Width = 160,
                Height = 25,
                Text = "Your Name Here",
                FontFamily = "Arial",
                FontSize = 14,
                IsBold = true,
                TextColor = "#111827",
                Alignment = TextAlignment.Left,
                ZIndex = 1
            });

            template.Front.Elements.Add(new TextElement
            {
                X = 20,
                Y = 48,
                Width = 160,
                Height = 18,
                Text = "Your Job Title",
                FontFamily = "Segoe UI",
                FontSize = 9,
                TextColor = "#4B5563",
                Alignment = TextAlignment.Left,
                ZIndex = 2
            });

            return template;
        }

        public static string UserDataDir => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CallingCardStudio");

        public static string SavedTemplatesDir => Path.Combine(UserDataDir, "SavedTemplates");
        public static string LastSessionPath => Path.Combine(UserDataDir, "last_session.cct.json");

        public static void SaveLastSession(CardTemplate? template)
        {
            if (template == null) return;
            try
            {
                Directory.CreateDirectory(UserDataDir);
                SaveTemplate(template, LastSessionPath);
            }
            catch { }
        }

        public static CardTemplate? LoadLastSession()
        {
            try
            {
                if (!File.Exists(LastSessionPath)) return null;
                return LoadTemplate(LastSessionPath);
            }
            catch
            {
                return null;
            }
        }

        public static string SaveToLibrary(CardTemplate template)
        {
            Directory.CreateDirectory(SavedTemplatesDir);
            string rawName = string.IsNullOrWhiteSpace(template.Name) ? "Untitled_Card" : template.Name.Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                rawName = rawName.Replace(c, '_');
            }
            string filePath = Path.Combine(SavedTemplatesDir, $"{rawName}.cct.json");
            SaveTemplate(template, filePath);
            return filePath;
        }

        public static System.Collections.Generic.List<(string FilePath, CardTemplate Template)> LoadLibraryTemplates()
        {
            var result = new System.Collections.Generic.List<(string, CardTemplate)>();
            try
            {
                if (!Directory.Exists(SavedTemplatesDir)) return result;
                foreach (string file in Directory.GetFiles(SavedTemplatesDir, "*.cct.json"))
                {
                    var tmpl = LoadTemplate(file);
                    if (tmpl != null)
                    {
                        result.Add((file, tmpl));
                    }
                }
            }
            catch { }
            return result;
        }
    }
}
