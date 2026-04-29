# FleeUI

> A [shadcn/ui](https://ui.shadcn.com)-inspired component library for **Blazor**.

FleeUI is a Razor Class Library that brings the look, feel, and composition patterns of
[shadcn/ui](https://ui.shadcn.com) to Blazor (WebAssembly and Server). Components are built
on top of **TailwindCSS v4** with the same design tokens, variants, and accessibility-minded
markup that made shadcn/ui popular in the React ecosystem.

> ⚠️ **Reference / inspiration:** This project uses [shadcn/ui](https://ui.shadcn.com) as its
> primary design and API reference. The goal is to provide an idiomatic Blazor port of the
> same components, not a 1:1 binding. Credit for the original design system goes to
> [@shadcn](https://github.com/shadcn) and the shadcn/ui contributors.

---

## ✨ Features

- 🎨 **shadcn/ui-style design** — same tokens, variants, and visual language.
- ⚡ **TailwindCSS v4** — modern utility-first styling with CSS variables and OKLCH colors.
- 🧩 **50+ components** — buttons, dialogs, forms, tables, charts, overlays, navigation, and more.
- 🌑 **Theme tokens** — light/dark friendly via CSS variables (`--color-background`, `--color-primary`, ...).
- 🔤 **Inter + JetBrains Mono** — preconfigured font stack matching shadcn/ui.
- 🧱 **Composable** — render fragments, cascading state, slot-based APIs.
- 🪶 **No JS framework** — pure Blazor; lightweight JS interop only where required.
- 🎯 **.NET 10 / C# 14** ready.

## 📦 Projects

| Project       | Description                                                        |
| ------------- | ------------------------------------------------------------------ |
| `FleeUI.Core` | Razor Class Library containing all components, styles, and tokens. |
| `FleeUI.WASM` | Blazor WebAssembly demo / showcase app for every component.        |

---

## 🚀 Installation

> NuGet packaging is in progress. Until then, reference the project directly.

### Option 1 — Project reference

```xml
<ItemGroup>
  <ProjectReference Include="..\FleeUI.Core\FleeUI.Core.csproj" />
</ItemGroup>
```

### Option 2 — NuGet (coming soon)

```bash
dotnet add package FleeUI.Core
```

### Prerequisites

- .NET 10 SDK
- Node.js 18+ (only required if you want to **rebuild** the bundled Tailwind CSS — consumers do not need Node)

---

## 🔧 Setup in your Blazor app

### 1. Reference the package

Add a project or NuGet reference as shown above.

### 2. Add the stylesheet and fonts to `wwwroot/index.html` (WASM) or `App.razor` (Server)

```html
<head>
  <!-- Fonts (Inter + JetBrains Mono, matching shadcn/ui) -->
  <link rel="preconnect" href="https://fonts.googleapis.com" />
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
  <link rel="stylesheet"
        href="https://fonts.googleapis.com/css2?family=Inter:wght@100..900&family=JetBrains+Mono:ital,wght@0,100..800;1,100..800&display=swap" />

  <!-- FleeUI styles -->
  <link rel="stylesheet" href="_content/FleeUI.Core/css/flee-ui.css" />
</head>
```

### 3. Import the namespaces in `_Imports.razor`

```razor
@using FleeUI.Core.Components
@using FleeUI.Core.Components.Alert
@using FleeUI.Core.Components.Button
@using FleeUI.Core.Components.Card
@using FleeUI.Core.Components.Dialog
@using FleeUI.Core.Components.Inputs
@using FleeUI.Core.Components.Layout
@using FleeUI.Core.Components.Toast
@* ...add the rest of the FleeUI.Core.Components.* namespaces you use *@
```

### 4. Register services (only if you use Toast/Sonner)

```csharp
// Program.cs
builder.Services.AddScoped<FleeToastService>();
```

### 5. Mount the toaster in your layout (optional, for toasts)

```razor
@* MainLayout.razor *@
<FleeLayout>
    <ChildContent>@Body</ChildContent>
</FleeLayout>

<FleeToaster />
```

---

## 🧪 Quick example

```razor
@page "/example"
@inject FleeToastService Toasts

<FleeCard>
    <Header>
        <FleeTypography Variant="h3">Welcome to FleeUI</FleeTypography>
    </Header>
    <Content>
        <FleeField Label="Email" Description="We'll never share your email.">
            <FleeTextInput @bind-Value="_email" Placeholder="you@example.com" />
        </FleeField>

        <FleeCheckbox @bind-Value="_terms">Accept terms and conditions</FleeCheckbox>
    </Content>
    <Footer>
        <FleeButton Variant="ButtonVariant.Outline">Cancel</FleeButton>
        <FleeButton OnClick="@(_ => Toasts.Show("Saved", "Welcome aboard!"))">Save</FleeButton>
    </Footer>
</FleeCard>

@code {
    private string? _email;
    private bool _terms;
}
```

---

## 🧱 Components

FleeUI includes shadcn/ui-equivalent components across the following categories:

**Layout & navigation**
Layout, Sidebar, Navigation Menu, Menubar, Breadcrumb, Pagination, Tabs, Separator,
Scroll Area, Resizable.

**Forms**
Text / Number / Date / DateTime inputs, Textarea, Checkbox, Radio Group, Switch,
Slider, Toggle, Toggle Group, Select, Native Select, Combobox, Date Picker, Calendar,
Input Group, Input OTP, Field, Label.

**Feedback & overlays**
Alert, Alert Dialog, Dialog, Drawer, Sheet, Popover, Tooltip, Hover Card, Toast,
Sonner, Progress, Spinner, Skeleton, Empty.

**Data display**
Table, Data Table, Card, Badge, Avatar, Aspect Ratio, Carousel, Chart, Item /
Item Group, Kbd, Typography.

**Menus**
Dropdown Menu, Context Menu, Command.

**Misc**
Accordion, Collapsible, Direction (RTL/LTR).

Run the WASM showcase to see every component live (see below).

---

## 🖥️ Running the showcase locally

```bash
git clone https://github.com/<your-org>/FleeUI.git
cd FleeUI/src

# (Optional) Restore Tailwind tooling — only needed if you'll rebuild CSS yourself.
cd FleeUI.Core
npm install
cd ..

# Run the demo app
dotnet run --project FleeUI.WASM
```

Then open the URL printed in the console. The sidebar lists every component and routes
to its individual demo page (e.g. `/demo/button`, `/demo/dialog`, `/demo/data-table`, ...).

---

## 🎨 Styling & theming

FleeUI uses **TailwindCSS v4** with shadcn/ui-style theme tokens defined in
`FleeUI.Core/Styles/app.css`:

```css
@theme {
    --color-background: oklch(1 0 0);
    --color-foreground: oklch(0.145 0 0);
    --color-primary: oklch(0.205 0 0);
    --color-primary-foreground: oklch(0.985 0 0);
    --color-destructive: oklch(0.577 0.245 27.325);
    /* ...etc. */
}
```

Override these CSS variables in your own stylesheet to recolor or theme the library
without touching the components.

### Rebuilding the bundled CSS

The compiled stylesheet (`FleeUI.Core/wwwroot/css/flee-ui.css`) is generated by Tailwind's
CLI. An MSBuild target runs `npm run build:css` automatically before each build. To
rebuild manually:

```bash
cd FleeUI.Core
npm run build:css      # one-shot
npm run watch:css      # watch mode
```

If you use FleeUI utility classes that are not exercised by the source projects, add an
`@source` directive in your own Tailwind entry — or extend `FleeUI.Core/Styles/app.css`
to include the path.

---

## 🤝 Contributing

Issues and PRs are welcome. Please:

1. Match the shadcn/ui equivalent's API where reasonable.
2. Use Tailwind utilities and the existing theme tokens.
3. Keep components composable and accessible.

---

## 📜 License & credits

- Code: MIT (see `LICENSE`).
- Design system inspiration and component API reference: **[shadcn/ui](https://ui.shadcn.com)**
  by [@shadcn](https://github.com/shadcn) — used under the terms of its MIT license.
- Fonts: [Inter](https://rsms.me/inter/) and [JetBrains Mono](https://www.jetbrains.com/lp/mono/).

This project is **not affiliated** with shadcn or shadcn/ui. It is an independent, Blazor-flavored
re-implementation that follows the same design language.
