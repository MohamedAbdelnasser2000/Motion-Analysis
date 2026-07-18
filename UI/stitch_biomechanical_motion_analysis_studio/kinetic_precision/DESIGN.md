---
name: Kinetic Precision
colors:
  surface: '#0b1326'
  surface-dim: '#0b1326'
  surface-bright: '#31394d'
  surface-container-lowest: '#060e20'
  surface-container-low: '#131b2e'
  surface-container: '#171f33'
  surface-container-high: '#222a3d'
  surface-container-highest: '#2d3449'
  on-surface: '#dae2fd'
  on-surface-variant: '#c2c6d6'
  inverse-surface: '#dae2fd'
  inverse-on-surface: '#283044'
  outline: '#8c909f'
  outline-variant: '#424754'
  surface-tint: '#adc6ff'
  primary: '#adc6ff'
  on-primary: '#002e6a'
  primary-container: '#4d8eff'
  on-primary-container: '#00285d'
  inverse-primary: '#005ac2'
  secondary: '#4edea3'
  on-secondary: '#003824'
  secondary-container: '#00a572'
  on-secondary-container: '#00311f'
  tertiary: '#ffb95f'
  on-tertiary: '#472a00'
  tertiary-container: '#ca8100'
  on-tertiary-container: '#3e2400'
  error: '#ffb4ab'
  on-error: '#690005'
  error-container: '#93000a'
  on-error-container: '#ffdad6'
  primary-fixed: '#d8e2ff'
  primary-fixed-dim: '#adc6ff'
  on-primary-fixed: '#001a42'
  on-primary-fixed-variant: '#004395'
  secondary-fixed: '#6ffbbe'
  secondary-fixed-dim: '#4edea3'
  on-secondary-fixed: '#002113'
  on-secondary-fixed-variant: '#005236'
  tertiary-fixed: '#ffddb8'
  tertiary-fixed-dim: '#ffb95f'
  on-tertiary-fixed: '#2a1700'
  on-tertiary-fixed-variant: '#653e00'
  background: '#0b1326'
  on-background: '#dae2fd'
  surface-variant: '#2d3449'
typography:
  display:
    fontFamily: Inter
    fontSize: 32px
    fontWeight: '700'
    lineHeight: 40px
    letterSpacing: -0.02em
  headline:
    fontFamily: Inter
    fontSize: 24px
    fontWeight: '700'
    lineHeight: 32px
  subheading:
    fontFamily: Inter
    fontSize: 18px
    fontWeight: '600'
    lineHeight: 26px
  body:
    fontFamily: Inter
    fontSize: 14px
    fontWeight: '400'
    lineHeight: 20px
  label:
    fontFamily: Inter
    fontSize: 12px
    fontWeight: '500'
    lineHeight: 16px
    letterSpacing: 0.05em
  caption:
    fontFamily: Inter
    fontSize: 12px
    fontWeight: '400'
    lineHeight: 16px
  headline-mobile:
    fontFamily: Inter
    fontSize: 20px
    fontWeight: '700'
    lineHeight: 28px
rounded:
  sm: 0.25rem
  DEFAULT: 0.5rem
  md: 0.75rem
  lg: 1rem
  xl: 1.5rem
  full: 9999px
spacing:
  gap-xs: 4px
  gap-sm: 8px
  gap-md: 16px
  gap-lg: 24px
  sidebar-width: 240px
  sidebar-collapsed: 64px
  container-padding: 24px
  card-padding: 16px
---

## Brand & Style

The design system is engineered for the high-stakes environment of biomechanical analysis, where precision and rapid data interpretation are paramount. The brand personality is **Technical, Authoritative, and Performance-Driven**, mirroring the focus of professional sports scientists and medical practitioners. 

The visual style utilizes a **Modern Corporate** aesthetic with a lean toward **High-Contrast Digital Instrumentation**. The interface is structured around a modular card-based architecture that provides a stable container for complex data visualizations, skeletal tracking overlays, and performance metrics. To ensure legibility in varied lighting conditions—from dimly lit clinics to high-brightness outdoor athletic facilities—the system employs a deep slate background with crisp, vibrant interactive elements.

## Colors

The palette is optimized for a **High-Contrast Dark Mode** to reduce eye strain during prolonged analysis and to make colorful data visualizations pop. 

- **Foundation:** The "Slate" scales provide deep, cool-toned neutrals that create a sophisticated technical atmosphere. The background uses Slate 900, while panels and cards step up in value to create hierarchy.
- **Action:** Primary Blue is used for critical paths and focus states. Emerald and Amber serve as secondary and accent colors to differentiate between various data streams (e.g., left limb vs. right limb).
- **Feedback:** Semantic colors (Green, Yellow, Red) are strictly reserved for status indicators, range-of-motion alerts, and error states to ensure immediate cognitive recognition.

## Typography

The typography system relies on **Inter** for its exceptional legibility in data-heavy environments and its neutral, technical character. For Arabic localization, **Tajawal** is the designated partner font, maintaining a consistent geometric sans-serif feel that aligns with the Latin character set.

- **Data Density:** Body text is set at 14px to allow for high information density without sacrificing readability.
- **Hierarchy:** Bold weights are used for headings to anchor the eye, while uppercase labels with slight tracking are used for metadata and category headers.
- **RTL Support:** Alignment and line-heights are adjusted automatically for Arabic text to accommodate the different vertical proportions of the script.

## Layout & Spacing

This design system utilizes a **Fluid Grid with Fixed Structural Anchors** tailored for desktop use. 

- **Sidebar:** A 240px navigation sidebar anchors the left side (right side in RTL). It can collapse to 64px to maximize the analysis workspace.
- **Grid:** A 12-column system handles content distribution, with a standard 16px gutter between cards. 
- **RTL Behavior:** The entire layout mirrors across the vertical axis for Arabic. Sidebars, icons, and progress directions (start to end) must flip to maintain logical flow.
- **Density:** High-density spacing (8px/16px) ensures that dashboards can display multiple video feeds and telemetry charts simultaneously.

## Elevation & Depth

To maintain a clean, technical appearance, this design system avoids heavy shadows, instead using **Tonal Layering and Low-Contrast Outlines**.

- **Level 0 (Background):** Slate 900 (#0F172A). The "floor" of the application.
- **Level 1 (Panels):** Slate 800 (#1E293B). Used for secondary navigation sidebars or header areas.
- **Level 2 (Cards/Modals):** Slate 700 (#334155). These are the primary interactive containers. They feature a 1px border of Slate 600 to provide definition against the panel background.
- **Interactive Depth:** Hover states on cards are indicated by a subtle brightening of the background color or a primary-colored 2px border, rather than a shadow "lift."

## Shapes

The shape language strikes a balance between professional rigidity and modern accessibility.

- **Primary Radius:** 0.5rem (8px) for standard components like buttons and inputs.
- **Large Radius:** 1rem (16px) for main content cards and modals to create a clear "container" feel.
- **Controls:** Status indicators and specific toggle icons use circular (pill) shapes to differentiate them from structural data containers.

## Components

- **Buttons:** High-contrast solid fills for primary actions. Ghost buttons (outline only) for secondary actions to maintain a clean visual hierarchy. In RTL, "back" and "forward" icons are mirrored.
- **Cards:** The core of the UI. Must include a header area for titles and actions, a content body with 16px padding, and an optional footer for metadata.
- **Circular Gauges:** Used for real-time biomechanical metrics (e.g., joint angles). These use the Primary, Secondary, and Accent colors to represent different data sets.
- **Data Tables:** Row-based with alternating "zebra" stripes (using Slate 800 and Slate 700). High-contrast Text Primary for data values and Text Secondary for labels.
- **Status Indicators:** Small 8px dots or subtle badges using semantic colors. In RTL, labels appear to the left of the indicator.
- **Input Fields:** Dark backgrounds (Slate 900) with Slate 500 borders. Focus state uses a 2px Primary Blue glow.