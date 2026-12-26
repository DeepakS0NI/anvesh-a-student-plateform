# CampusFlow React frontend

React and Vite frontend for the ASP.NET Student API in the parent project. It supports cookie based sign-in, OTP backed account registration, and student list, create, edit, delete, search, and sort.

## Run locally

1. Start the ASP.NET API with its HTTPS profile (`https://localhost:7046`).
2. In this folder, install dependencies and start Vite:

   ```sh
   npm install
   npm run dev
   ```

3. Open `http://localhost:5173`.

The API URL defaults to `https://localhost:7046`. Set `VITE_API_URL` in a local `.env` file if the API uses a different address. The API CORS policy includes the local Vite origin; production frontend origins should be added to that policy before deployment.

Registration sends a code to the entered email. Enter that code in the registration form; the API validates it during account creation. Creating a directory record also asks for an initial password because that field is required by the student create endpoint.
