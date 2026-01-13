interface LegalViewerProps {
  content: string;
}

export default function LegalViewer({ content }: LegalViewerProps) {
  // Basic formatting: split by lines, assume some markdown-like
  const lines = content.split('\n');
  return (
    <div className="prose max-w-none text-gray-800">
      {lines.map((line, index) => {
        if (line.startsWith('# ')) {
          return <h1 key={index} className="text-2xl font-bold mt-4 mb-2">{line.slice(2)}</h1>;
        } else if (line.startsWith('## ')) {
          return <h2 key={index} className="text-xl font-semibold mt-3 mb-1">{line.slice(3)}</h2>;
        } else if (line.startsWith('- ')) {
          return <li key={index} className="ml-4">{line.slice(2)}</li>;
        } else if (line.trim() === '') {
          return <br key={index} />;
        } else {
          return <p key={index} className="mb-1">{line}</p>;
        }
      })}
    </div>
  );
}