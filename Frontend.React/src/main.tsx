import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
// @ts-expect-error CSS imports are handled by the bundler and lack TypeScript declarations.
import "./assets/index.css";
import App from "./App";
import Providers from "./AppProviders";

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <Providers>
      <App />
    </Providers>
  </StrictMode>,
);
