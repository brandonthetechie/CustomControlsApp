# Custom Scrolling Calendar & Timer Control (WPF / Windows Forms)

## About The Project
A custom-engineered graphical control component built from scratch in C#. Rather than relying on standard, pre-built operating system date/time pickers, this project implements a fully interactive, mouse-driven **scrolling timer and calendar wheel** inspired by modern mobile UI design.

The control consists of three distinct numerical segments (Hours/Minutes/Seconds or Days/Months/Years) packaged inside a reusable object-oriented class structure.

## Core Interaction Mechanics
1. **Dynamic Hover Expansion (`OnMouseMove` / `OnMouseLeave`):** In its default state, each section displays a single clean value. When the user hovers the cursor over a column, the interface dynamically expands vertically to display a contextual scrolling list (previous and next values).
2. **Mouse Wheel Integration (`MouseWheel` Events):** Hovering over a column allows users to seamlessly increment or decrement values using their mouse scroll wheel or laptop trackpad, with built-in wrapping logic that respects custom Min/Max numerical bounds.
3. **Click-to-Scroll Backup Alternative:** Provides secondary click handlers allowing users to increment or decrement values by clicking directly on the revealed upper/lower list targets.
4. **Custom GDI+ / Paint Rendering:** Bypasses heavy default UI controls by rendering numbers, borders, and backgrounds dynamically through optimized graphical painting events (`OnPaint`) paired with double-buffering to eliminate screen flicker.

## Gameplay Demonstration (Screen Recording)


https://github.com/user-attachments/assets/67ea27cc-942b-40b5-9151-897342d99a3e



## App Walkthrough & Screenshots

### 1. Default Collapsed State

<img width="1917" height="1045" alt="Screenshot 2026-12-21 135510" src="https://github.com/user-attachments/assets/d96cd913-eeb4-4774-a526-3191889477af" />


### 2. Active Hover State (Expanded List)

<img width="1912" height="1045" alt="Screenshot 2026-12-21 135658" src="https://github.com/user-attachments/assets/23db9f13-df58-41ea-be13-117d0996e1b1" />

<img width="1917" height="1050" alt="Screenshot 2026-12-21 135623" src="https://github.com/user-attachments/assets/4c43627b-f4e8-45ab-8db2-a250d7b770e1" />

### 3. Multi-State Component Demonstration (Time vs. Date)

<img width="1917" height="1047" alt="Screenshot 2026-12-21 135923" src="https://github.com/user-attachments/assets/0dffeeec-84a7-452c-9d35-227dddef5d52" />


## Built With
* C#
* Windows Forms / WPF Architecture
* Visual Studio

## Technical Highlights
* **Custom Control Inheritance:** Inherits from core UI classes to create an entirely proprietary component with custom properties (`MinValue`, `MaxValue`, `Value`).
* **Flicker-Free Double Buffering:** Enabled `DoubleBuffered = true` to guarantee ultra-smooth graphical rendering during rapid mouse wheel scrolls.
* **Encapsulated State Management:** Reusable architecture allows multiple independent instances of the control to run on a single form simultaneously configured for completely different data sets (e.g., clocks vs. calendars).
