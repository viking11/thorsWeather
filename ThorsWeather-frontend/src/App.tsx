import { Box } from "@mui/material";
import { LandingPage } from "./pages/LandingPage.tsx";
import { Hero } from "./components/hero/Hero.tsx";
import { Footer } from "./components/footer/Footer.tsx";

function App() {
  return (
    <Box sx={{ minHeight: "100vh", display: "flex", flexDirection: "column" }}>
      <Hero />
      <Box component="main" sx={{ flex: 1 }}>
        <LandingPage />
      </Box>
      <Footer />
    </Box>
  );
}

export default App;
