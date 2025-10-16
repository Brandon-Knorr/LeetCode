# My C# LeetCode Solutions

This repository contains my personal solutions to various problems from LeetCode, implemented in C#. The primary goal of this project is to serve as a portfolio piece, showcasing my problem-solving skills and my ability to write clean, efficient, and well-tested code.

## Project Structure

The project is organized into a single Visual Studio solution with two main projects:

- `src/LeetCodeSolutions`: A .NET Class Library that contains the actual solution code. Solutions are organized into folders based on their difficulty (Easy, Medium, Hard).
- `tests/LeetCodeSolutions.Tests`: An MSTest project for unit testing the solutions. The test file structure mirrors the main solutions project, making it easy to find the tests for any given problem.

This separation of concerns ensures that the solution logic is decoupled from the testing logic, which is a standard practice in software development.

## How to Run Tests

You can run all the unit tests from the command line or within Visual Studio.

### Using the .NET CLI

1.  Navigate to the root directory of the solution in your terminal.
2.  Run the following command:
    ```bash
    dotnet test
    ```

### Using Visual Studio

1.  Open the `YourProjectName.sln` file in Visual Studio.
2.  Open the "Test Explorer" window (`Test` > `Test Explorer`).
3.  Click the "Run All Tests" button.

## Solved Problems

| #   | Title              | Difficulty | Solution                                                    | Test                                                                     |
| :-- | :----------------- | :--------- | :---------------------------------------------------------- | :----------------------------------------------------------------------- |
| 1   | Two Sum            | Easy       | [C#](./src/LeetCodeSolutions/Easy/1_TwoSum.cs)              | [C#](./tests/LeetCodeSolutions.Tests/Easy/1_TwoSumTests.cs)              |
| 217 | Contains Duplicate | Easy       | [C#](./src/LeetCodeSolutions/Easy/217_ContainsDuplicate.cs) | [C#](./tests/LeetCodeSolutions.Tests/Easy/217_ContainsDuplicateTests.cs) |
| ... | More To Come!      | ...        | More to Come!                                               | ...                                                                      |
