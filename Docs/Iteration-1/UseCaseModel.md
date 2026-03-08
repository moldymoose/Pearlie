# Iteration 1
- Use Case: Query Providers by State
- Actors: User
- Goals: Provide user with a list of all available dental providers.
- Preconditions: Program is installed on system.
- Description: Admin starts web server.  User accesses web application and requests list of dental providers.
- Steps:

| Actor Action| System Response |
| -------------- | --------------- |
| 1. User navigates to URL of web applcation |  |
|  | 2. Web server presents user with web application  |
| 3. User uses web application to request available providers in a particular state|  |
|  | 4. Web application displays list of available providers in that state. |

- Postconditions: Web app continues to display providers until user repeats step 3 with new state, or web server is shutdown.