# Spec: Main Interface - Creative Redesign

## ADDED Requirements

### Requirement: Gradient Visual Style
The application SHALL use gradient backgrounds to create a distinct visual identity.

#### Scenario: Sidebar Gradient
- **WHEN** the application displays the sidebar
- **THEN** it SHALL render a linear gradient background from Top-Left to Bottom-Right
- **AND** the colors SHALL be vibrant (e.g., Purple to Blue) distinct from standard solid gray/blue

### Requirement: Organic Shapes
UI elements SHALL distinct organic shapes (rounded corners) instead of sharp rectangles.

#### Scenario: Rounded Navigation Buttons
- **WHEN** displaying navigation buttons
- **THEN** buttons SHALL have rounded corners (border radius >= 20px)
- **AND** active buttons SHALL display as a distinct pill shape

## MODIFIED Requirements

### Requirement: Theme Color System (Modified)
The theme system SHALL support gradient definitions.
- **Old Behavior**: Single solid colors for backgrounds.
- **New Behavior**: Primary backgrounds support gradient definitions (StartColor, EndColor, Angle).

#### Scenario: Gradient Configuration
- **WHEN** configuring the theme
- **THEN** `ThemeColors` SHALL provide `SidebarGradientStart` and `SidebarGradientEnd` properties

### Requirement: Navigation Button Active State (Modified)
Active state indication SHALL be stylized creatively.

#### Scenario: Creative Active State
- **WHEN** a button is active
- **THEN** it SHALL NOT just darken the background
- **BUT** MAY use a translucent white overlay OR a glowing border indicator
- **AND** text SHALL remain high-contrast

## REMOVED Requirements
_None._
