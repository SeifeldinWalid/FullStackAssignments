import ProductList from "./components/list/ProductList";
import "./App.css";

function App() {
  return (
    <div className="app">
      <header>
        <h1>Product Catalog</h1>
        <p>Browse our available products</p>
      </header>

      <main>
        <ProductList />
      </main>
    </div>
  );
}

export default App;
