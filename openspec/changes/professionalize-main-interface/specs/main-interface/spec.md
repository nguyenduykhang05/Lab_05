# Spec: Main Interface - Professional Design

## ADDED Requirements

### Requirement: Theme Color System
The application SHALL implement a centralized theme color system for consistent visual styling across the main interface.

#### Scenario: Consistent color usage
- **WHEN** the application starts
- **THEN** all UI elements SHALL use colors defined in the theme system
- **AND** the sidebar SHALL use dark blue-gray background (`Color.FromArgb(44, 62, 80)`)
- **AND** the header SHALL use white background with colored accent elements

#### Scenario: Theme extensibility
- **WHEN** a developer needs to change the color scheme
- **THEN** they SHALL only need to modify the centralized theme class
- **AND** all UI elements SHALL automatically reflect the new colors

### Requirement: Navigation Button Active State
The main navigation sidebar SHALL clearly indicate which section is currently active.

#### Scenario: Active button visual feedback  
- **WHEN** a user clicks a navigation button (e.g., Dashboard, Students)
- **THEN** that button SHALL be visually highlighted with distinct background color
- **AND** the button text SHALL change to semibold weight
- **AND** only one navigation button SHALL be in active state at a time

#### Scenario: Active state persistence
- **WHEN** a navigation section is loaded
- **THEN** the corresponding sidebar button SHALL remain in active state
- **AND** other buttons SHALL return to default state

### Requirement: Interactive Hover Effects  
Navigation buttons SHALL provide visual feedback when the user hovers over them.

#### Scenario: Hover state activation
- **WHEN** the user moves the mouse cursor over a navigation button
- **THEN** the button background color SHALL change to a highlight color (lighter blue)
- **AND** the mouse cursor SHALL change to a hand pointer
- **AND** the transition SHALL be smooth and immediate

#### Scenario: Hover state on active button
- **WHEN** the user hovers over the currently active button
- **THEN** the button SHALL maintain its active state styling
- **AND** SHALL NOT change to hover state

#### Scenario: Hover state deactivation
- **WHEN** the user moves the mouse cursor away from a button
- **THEN** the button SHALL return to its previous state (active or default)

### Requirement: Icon Integration
All navigation buttons SHALL display appropriate vector icons alongside text labels.

#### Scenario: Icon display for navigation items
- **WHEN** the main form loads
- **THEN** each navigation button SHALL display a relevant icon
- **AND** icons SHALL be positioned to the left of the text label
- **AND** icons SHALL be vector-based using Segoe MDL2 Assets font

#### Scenario: Icon mapping
- **WHEN** rendering navigation buttons
- **THEN** Dashboard SHALL use Home icon (`\uE80F`)
- **AND** Students SHALL use Contact icon (`\uE77B`)
- **AND** Faculties SHALL use Library icon (`\uE821`)  
- **AND** Majors SHALL use Education icon (`\uE8F1`)
- **AND** Report SHALL use Document icon (`\uE8A5`)
- **AND** Exit SHALL use SignOut icon (`\uE8BB`)

### Requirement: Professional Typography
The interface SHALL use professional typography with clear visual hierarchy.

#### Scenario: Font consistency
- **WHEN** displaying text in the interface
- **THEN** all text SHALL use the Segoe UI font family
- **AND** navigation buttons SHALL use 11pt font size
- **AND** header title SHALL use 14pt bold font

#### Scenario: Visual hierarchy
- **WHEN** viewing the main interface
- **THEN** the header title SHALL be visually prominent with larger, bold font
- **AND** active navigation items SHALL use semibold font weight
- **AND** inactive navigation items SHALL use regular font weight

### Requirement: Improved Layout Spacing
The main interface SHALL use consistent and adequate spacing between UI elements.

#### Scenario: Sidebar dimensions
- **WHEN** the main form is displayed
- **THEN** the sidebar SHALL be 240 pixels wide
- **AND** each navigation button SHALL be 55 pixels tall
- **AND** buttons SHALL have 15 pixels left padding for icon/text spacing

#### Scenario: Header dimensions  
- **WHEN** displaying the header
- **THEN** the header panel SHALL be 65 pixels tall
- **AND** the title label SHALL have 20 pixels left padding

#### Scenario: Logo area
- **WHEN** displaying the logo panel
- **THEN** it SHALL be 100 pixels tall at the top of the sidebar
- **AND** SHALL contain centered application branding

### Requirement: Modern Button Styling
Navigation buttons SHALL use modern flat design principles.

#### Scenario: Flat appearance
- **WHEN** rendering navigation buttons
- **THEN** buttons SHALL use FlatStyle.Flat
- **AND** button borders SHALL be removed (BorderSize = 0)
- **AND** text SHALL be left-aligned

#### Scenario: Color states
- **WHEN** a button is in default state
- **THEN** it SHALL have the sidebar background color
- **WHEN** a button is in active state  
- **THEN** it SHALL have a darker background color (`Color.FromArgb(52, 73, 94)`)
- **WHEN** a button is being hovered
- **THEN** it SHALL have a blue highlight color (`Color.FromArgb(52, 152, 219)`)

### Requirement: Content Area Styling
The main content area SHALL have appropriate background styling.

#### Scenario: Content background
- **WHEN** displaying the content panel  
- **THEN** it SHALL use a light gray background (`Color.FromArgb(236, 240, 241)`)
- **AND** it SHALL fill the remaining space after sidebar and header
- **AND** child forms/controls SHALL dock properly within the content area

### Requirement: Professional Logo Area
The logo area SHALL provide professional application branding.

#### Scenario: Logo display
- **WHEN** the application starts
- **THEN** the logo panel SHALL display the application name "QLSV V2.0"
- **AND** text SHALL be centered and use large, bold font (16pt)
- **AND** text color SHALL be white against the dark sidebar background

### Requirement: Exit Button Distinction
The exit button SHALL be visually distinct from other navigation buttons.

#### Scenario: Exit button positioning
- **WHEN** displaying the sidebar
- **THEN** the exit button SHALL be docked at the bottom of the sidebar
- **AND** SHALL be separated visually from navigation buttons

#### Scenario: Exit button styling
- **WHEN** rendering the exit button
- **THEN** it MAY use a distinctive color (such as red) on hover
- **AND** SHALL maintain consistent sizing with other buttons

## MODIFIED Requirements

_No existing requirements are being modified in this change._

## REMOVED Requirements

_No requirements are being removed in this change._
