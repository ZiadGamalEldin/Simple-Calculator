# Simple Calculator

A calculator built with C# (Windows Forms) focused on solving a non-trivial problem: **evaluating mathematical expressions reliably**.

<img width="411" height="689" alt="{616443FB-C3F6-4CA5-863F-124985704444}" src="https://github.com/user-attachments/assets/ade48ee5-2f24-4b58-b3c2-0b8b2348da78" />


## What it handles

- Validates input to prevent invalid expressions
- Prevents consecutive operators and invalid starting input
- Restricts multiple decimal points in a single number
- Applies correct operator precedence (`× ÷ %` before `+ -`)
- Supports nested parentheses
- Handles division by zero safely
- Includes `ANS` to reuse the last result

## Core Idea

Instead of relying on built-in evaluators, the expression is processed manually:
- Input is sanitized and validated
- Expression is parsed into tokens
- Operations are applied based on precedence rules
- Result is computed step-by-step

## Why this matters

Most beginner calculators just chain operations.  
This one attempts to behave like a real calculator by handling edge cases and enforcing proper evaluation rules.

## Stack

- C#
- .NET
- Windows Forms

## Limitations

- No scientific functions
- No expression history
- UI is minimal
- Input validation can be further improved to handle more edge cases

## Context

This project was built as part of learning Windows Forms, with a primary focus on implementing expression evaluation logic rather than building a fully polished product.

## Author

Ziad
