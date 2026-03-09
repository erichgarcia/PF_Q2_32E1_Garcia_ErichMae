import { useEffect, useState } from "react"
import PokemonCard from "./components/PokemonCard"
import PokemonSelector from "./components/PokemonSelector"

type Pokemon = {
  id: number
  name: string
  type: string
  imageUrl: string
  description: string
}

export default function App() {
  const [pokemon, setPokemon] = useState<Pokemon | null>(null)

  function handleSelect(name: string) {
    if (!name) return

    fetch(`http://localhost:5241/api/pokemon/${name}`)
      .then((res) => res.json())
      .then((data) => setPokemon(data))
      .catch((error) => console.error(error))
  }

  useEffect(() => {
    handleSelect("Pikachu")
  }, [])

  return (
    <div style={{ textAlign: "center", marginTop: "40px" }}>
      <h1>Pokemon Explorer</h1>
      <PokemonSelector onSelect={handleSelect} />
      {pokemon && <PokemonCard pokemon={pokemon} />}
    </div>
  )
}