type Pokemon = {
  id: number
  name: string
  type: string
  imageUrl: string
  description: string
}

type Props = {
  pokemon: Pokemon
}

export default function PokemonCard({ pokemon }: Props) {
  return (
    <div style={{ marginTop: "20px" }}>
      <h2>{pokemon.name}</h2>
      <img src={pokemon.imageUrl} alt={pokemon.name} width={200} />
      <p><strong>Type:</strong> {pokemon.type}</p>
      <p>{pokemon.description}</p>
    </div>
  )
}