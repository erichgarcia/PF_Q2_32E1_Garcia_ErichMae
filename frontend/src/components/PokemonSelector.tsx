type Props = {
  onSelect: (name: string) => void
}

export default function PokemonSelector({ onSelect }: Props) {
  const pokemonList = ["Pikachu", "Charmander", "Squirtle", "Bulbasaur"]

  return (
    <div>
      <select onChange={(e) => onSelect(e.target.value)} defaultValue="Pikachu">
        {pokemonList.map((pokemon) => (
          <option key={pokemon} value={pokemon}>
            {pokemon}
          </option>
        ))}
      </select>
    </div>
  )
}