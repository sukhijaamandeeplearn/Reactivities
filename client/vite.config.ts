import { defineConfig } from "vite";
import react, { reactCompilerPreset } from "@vitejs/plugin-react";
import babel from "@rolldown/plugin-babel";

import fs from "fs";

// https://vite.dev/config/
export default defineConfig({
  server: {
    port: 3000,
    https: {
      // Ensure these filenames match exactly what mkcert generated
      key: fs.readFileSync("./localhost-key.pem"),
      cert: fs.readFileSync("./localhost.pem"),
    },
    // Optional: open the browser automatically on start
    open: true,
  },
  plugins: [react(), babel({ presets: [reactCompilerPreset()] })],
});
