import { BrowserRouter, Route, Routes } from "react-router-dom";
import { HomePage } from "./routes/home-page.tsx";
import { Header } from "./components/page/header.tsx";
import { Footer } from "./components/page/footer.tsx";
import { TitleContext } from "./components/title/title-context.tsx";
import { TitlePositionApp } from "./components/title/use-title.tsx";

function App() {
  return (
    <>
      <TitleContext
        titles={[{ position: TitlePositionApp, title: "Bot-Manager" }]}
      >
        <BrowserRouter>
          <Header />
          <Routes>
            <Route path="/" element={<HomePage />} />
          </Routes>
          <Footer />
        </BrowserRouter>
      </TitleContext>
    </>
  );
}

export default App;
