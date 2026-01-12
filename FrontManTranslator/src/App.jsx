import React, { useState } from 'react';
import axios from 'axios';
import { 
  ShieldAlert, Send, Loader2, Ghost, 
  MessageSquareQuote, AlertCircle, Languages, Flag 
} from 'lucide-react';

function App() {
  const [phrase, setPhrase] = useState('');
  const [translation, setTranslation] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const API_URL = import.meta.env.VITE_API_URL;

  const handleTranslate = async (e) => {
    e.preventDefault();
    if (!phrase.trim()) return;

    setLoading(true);
    setError(null);
    setTranslation('');

    try {
      const response = await axios.post(`${API_URL}/decode`, { phrase });
      setTranslation(response.data);
    } catch (err) {
      setError("Error de conexión con el servidor.");
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900 selection:bg-red-500/20 selection:text-red-900 font-sans relative overflow-x-hidden">
      
      <div className="fixed inset-0 pointer-events-none opacity-30">
        <div className="absolute -top-[10%] -left-[10%] w-[40%] h-[40%] bg-red-200 rounded-full blur-[120px]" />
        <div className="absolute top-[60%] -right-[10%] w-[30%] h-[50%] bg-orange-200 rounded-full blur-[120px]" />
      </div>

      <div className="relative z-10 max-w-4xl mx-auto px-4 py-8 md:py-16 flex flex-col min-h-screen">
        
        <header className="flex flex-col items-center mb-8 md:mb-16 text-center relative">
          
          <div className="absolute -top-2 -right-2 md:right-0 bg-red-600 text-white text-xs md:text-sm font-black px-3 py-1.5 md:px-5 md:py-2.5 rounded-lg rotate-12 shadow-md z-20">
            +18
          </div>

          <div className="bg-red-100 p-4 rounded-full mb-6 shadow-sm">
            <ShieldAlert className="text-red-600 w-12 h-12 md:w-16 md:h-16" />
          </div>
          
          <div className="flex items-center justify-center gap-4 md:gap-10 w-full px-2">
            <Flag className="w-12 h-12 md:w-24 md:h-24 text-red-600 opacity-90 transform -rotate-[25deg] drop-shadow-lg" />
            
            <h1 className="text-4xl md:text-7xl font-black tracking-tighter uppercase italic text-slate-900 leading-none">
              TRADUCTOR DE <span className="text-red-600 block sm:inline">HOMBRES</span>
            </h1>
            
            <Flag className="w-12 h-12 md:w-24 md:h-24 text-red-600 opacity-90 transform rotate-[25deg] drop-shadow-lg" />
          </div>
          
          <p className="text-slate-500 font-bold mt-8 text-sm md:text-lg max-w-xl leading-relaxed uppercase tracking-tight">
            Ingresá la frase exacta que recibiste de un hombre para que el sistema traduzca lo que quiso decir.
          </p>
        </header>

        <main className="grid gap-8 flex-grow">
          <section className="bg-white border-2 border-red-100 p-5 md:p-12 rounded-[2.5rem] shadow-2xl shadow-red-100/50">
            <form onSubmit={handleTranslate} className="space-y-6">
              <div className="space-y-4">
                <label className="flex items-center gap-2 text-[10px] md:text-xs font-black text-red-700 uppercase tracking-[0.2em] ml-2">
                  <MessageSquareQuote size={16} /> Frase a traducir
                </label>
                <div className="relative flex flex-col md:flex-row gap-3">
                  <input 
                    type="text"
                    value={phrase}
                    onChange={(e) => setPhrase(e.target.value)}
                    placeholder="Ej: 'No sos vos, soy yo'..."
                    className="w-full bg-slate-50 border border-slate-200 rounded-2xl py-5 px-6 text-lg md:text-2xl outline-none focus:ring-4 focus:ring-red-500/10 focus:border-red-500 transition-all text-slate-900 font-medium"
                  />
                  <button 
                    type="submit"
                    disabled={loading || !phrase}
                    className="bg-red-600 hover:bg-red-700 disabled:bg-slate-300 text-white py-4 md:py-0 px-10 rounded-2xl font-black transition-all flex items-center justify-center gap-3 shadow-xl shadow-red-600/20 active:scale-95 text-lg"
                  >
                    {loading ? <Loader2 className="animate-spin" size={24} /> : <Languages size={24} />}
                    <span className="uppercase tracking-tighter">{loading ? 'PROCESANDO' : 'TRADUCIR'}</span>
                  </button>
                </div>
              </div>
            </form>

            <div className="mt-12 pt-12 border-t border-red-50">
              <div className="min-h-[200px] flex flex-col items-center justify-center">
                {error ? (
                  <div className="flex items-center gap-3 text-red-700 bg-red-50 p-6 rounded-2xl border border-red-200">
                    <AlertCircle size={28} />
                    <span className="text-base font-bold uppercase tracking-tight">{error}</span>
                  </div>
                ) : translation ? (
                  <div className="text-center space-y-6 animate-in fade-in slide-in-from-bottom-8 duration-700 w-full px-2">
                     <p className="text-xs font-black text-red-500 uppercase tracking-[0.5em] opacity-60">Traducción:</p>
                     <p className="text-4xl md:text-6xl font-serif italic text-slate-900 leading-[1.1] break-words">
                      "{translation}"
                    </p>
                  </div>
                ) : (
                  <div className="flex flex-col items-center text-slate-200 space-y-4">
                    <Ghost size={80} strokeWidth={1.5} />
                    <p className="text-xs font-black uppercase tracking-[0.3em] text-slate-400">Sin datos de origen</p>
                  </div>
                )}
              </div>
            </div>
          </section>
        </main>
      </div>
    </div>
  );
}

export default App;