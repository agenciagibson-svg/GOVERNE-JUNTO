using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;

namespace Turba.BLL.Performance
{
    public class ContentMinifyStream : Stream
    {
        #region Member Variables

        private Stream sink;
        private StreamWriter sinkTextWriter;
        private ContentMinifyStreamContentType contentType;
        private long position;

        #endregion

        #region Construtores

        public ContentMinifyStream(string nomeArquivo, ContentMinifyStreamContentType contentType)
        {
            sinkTextWriter = new System.IO.StreamWriter(nomeArquivo, false);
            this.contentType = contentType;
        }

        public ContentMinifyStream(Stream sink, ContentMinifyStreamContentType contentType)
        {
            this.sink = sink;
            this.contentType = contentType;
        }

        #endregion

        #region Properties

        public override bool CanRead { get { return true; } }
        public override bool CanSeek { get { return true; } }
        public override bool CanWrite { get { return true; } }
        public override void Flush()
        {
            if (sinkTextWriter != null)
                sinkTextWriter.Flush();
            else
                sink.Flush();
        }
        public override long Length { get { return 0; } }

        public override long Position
        {
            get { return position; }
            set { position = value; }
        }
        public override int Read(byte[] buffer, int offset, int count)
        {
            return sink.Read(buffer, offset, count);
        }
        public override long Seek(long offset, SeekOrigin origin)
        {
            return sink.Seek(offset, origin);
        }
        public override void SetLength(long value)
        {
            sink.SetLength(value);
        }
        public override void Close()
        {
            if (sinkTextWriter != null)
                sinkTextWriter.Close();
            else
                sink.Close();
        }

        #endregion

        #region Write

        public void Write(string content)
        {
            content = ExecuteMinifier(content, this.contentType);

            if (sinkTextWriter != null)
                sinkTextWriter.Write(content);
            else
            {
                var outdata = Encoding.Default.GetBytes(content);
                sink.Write(outdata, 0, outdata.GetLength(0));
            }
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            this.Write((((sinkTextWriter != null) ? sinkTextWriter.Encoding : Encoding.Default).GetString(buffer, offset, count)));
        }

        #endregion

        #region ExecuteMinifier

        public static string ExecuteMinifier(string content, ContentMinifyStreamContentType contentType)
        {
            Func<string, string> replacer = null;
            switch (contentType)
            {
                case ContentMinifyStreamContentType.Html: replacer = (s =>
                {
                    //Viewstate
                    s = Regex.Replace(s, "\\<input type\\=\\\"hidden\\\" (name|id)\\=\\\"__VIEWSTATE\\\" .*? \\/>", "", RegexOptions.Compiled);
                    //Between Tags
                    s = Regex.Replace(s, @">(?! )\s+", ">", RegexOptions.Compiled);
                    //LineBreaks
                    s = Regex.Replace(s, @"([\n\s])+?(?<= {2,})<", "<", RegexOptions.Compiled);
                    return s;
                });
                    break;
                case ContentMinifyStreamContentType.Javascript: replacer = new JavaScriptMinifier().Minify;
                    break;
                case ContentMinifyStreamContentType.Css: replacer = (s =>
                {
                    s = Regex.Replace(s, @"/\*([^*]|[\r\n]|(\*+([^*/]|[\r\n])))*\*+/", string.Empty, RegexOptions.Compiled);
                    s = Regex.Replace(s, @"\s+", " ", RegexOptions.Compiled);
                    s = Regex.Replace(s, @"\s*{\s*", "{", RegexOptions.Compiled);
                    s = Regex.Replace(s, @"\s*}\s*", "}", RegexOptions.Compiled);
                    s = Regex.Replace(s, @"\s*;\s*", ";", RegexOptions.Compiled);
                    return s;
                });
                    break;
                default:
                    throw new Exception("Tipo de conteúdo para redução não implementado.");
            }

            return replacer(content);
        }

        #endregion

        public enum ContentMinifyStreamContentType
        {
            Html,
            Javascript,
            Css
        }

        #region JavaScriptMinifier

        private class JavaScriptMinifier
        {
            const int EOF = -1;

            StringReader sr;
            StringWriter sw;
            int theA;
            int theB;
            int theLookahead = EOF;

            public string Minify(string src) //removed the out file path  
            {
                using (sr = new StringReader(src))
                {
                    using (sw = new StringWriter())  //used to be a StreamWriter  
                    {
                        jsmin();
                        return sw.ToString(); // return the minified string  
                    }
                }
            }

            /* jsmin -- Copy the input to the output, deleting the characters which are 
                    insignificant to JavaScript. Comments will be removed. Tabs will be 
                    replaced with spaces. Carriage returns will be replaced with linefeeds. 
                    Most spaces and linefeeds will be removed. 
            */
            void jsmin()
            {
                theA = '\n';
                action(3);
                while (theA != EOF)
                {
                    switch (theA)
                    {
                        case ' ':
                            {
                                if (isAlphanum(theB))
                                {
                                    action(1);
                                }
                                else
                                {
                                    action(2);
                                }
                                break;
                            }
                        case '\n':
                            {
                                switch (theB)
                                {
                                    case '{':
                                    case '[':
                                    case '(':
                                    case '+':
                                    case '-':
                                        {
                                            action(1);
                                            break;
                                        }
                                    case ' ':
                                        {
                                            action(3);
                                            break;
                                        }
                                    default:
                                        {
                                            if (isAlphanum(theB))
                                            {
                                                action(1);
                                            }
                                            else
                                            {
                                                action(2);
                                            }
                                            break;
                                        }
                                }
                                break;
                            }
                        default:
                            {
                                switch (theB)
                                {
                                    case ' ':
                                        {
                                            if (isAlphanum(theA))
                                            {
                                                action(1);
                                                break;
                                            }
                                            action(3);
                                            break;
                                        }
                                    case '\n':
                                        {
                                            switch (theA)
                                            {
                                                case '}':
                                                case ']':
                                                case ')':
                                                case '+':
                                                case '-':
                                                case '"':
                                                case '\'':
                                                    {
                                                        action(1);
                                                        break;
                                                    }
                                                default:
                                                    {
                                                        if (isAlphanum(theA))
                                                        {
                                                            action(1);
                                                        }
                                                        else
                                                        {
                                                            action(3);
                                                        }
                                                        break;
                                                    }
                                            }
                                            break;
                                        }
                                    default:
                                        {
                                            action(1);
                                            break;
                                        }
                                }
                                break;
                            }
                    }
                }
            }
            /* action -- do something! What you do is determined by the argument: 
                    1   Output A. Copy B to A. Get the next B. 
                    2   Copy B to A. Get the next B. (Delete A). 
                    3   Get the next B. (Delete B). 
               action treats a string as a single character. Wow! 
               action recognizes a regular expression if it is preceded by ( or , or =. 
            */
            void action(int d)
            {
                if (d <= 1)
                {
                    put(theA);
                }
                if (d <= 2)
                {
                    theA = theB;
                    if (theA == '\'' || theA == '"')
                    {
                        for (; ; )
                        {
                            put(theA);
                            theA = get();
                            if (theA == theB)
                            {
                                break;
                            }
                            if (theA <= '\n')
                            {
                                throw new Exception(string.Format("Error: JSMIN unterminated string literal: {0}\n", theA));
                            }
                            if (theA == '\\')
                            {
                                put(theA);
                                theA = get();
                            }
                        }
                    }
                }
                if (d <= 3)
                {
                    theB = next();
                    if (theB == '/' && (theA == '(' || theA == ',' || theA == '=' ||
                                        theA == '[' || theA == '!' || theA == ':' ||
                                        theA == '&' || theA == '|' || theA == '?' ||
                                        theA == '{' || theA == '}' || theA == ';' ||
                                        theA == '\n'))
                    {
                        put(theA);
                        put(theB);
                        for (; ; )
                        {
                            theA = get();
                            if (theA == '/')
                            {
                                break;
                            }
                            else if (theA == '\\')
                            {
                                put(theA);
                                theA = get();
                            }
                            else if (theA <= '\n')
                            {
                                throw new Exception(string.Format("Error: JSMIN unterminated Regular Expression literal : {0}.\n", theA));
                            }
                            put(theA);
                        }
                        theB = next();
                    }
                }
            }
            /* next -- get the next character, excluding comments. peek() is used to see 
                    if a '/' is followed by a '/' or '*'. 
            */
            int next()
            {
                int c = get();
                if (c == '/')
                {
                    switch (peek())
                    {
                        case '/':
                            {
                                for (; ; )
                                {
                                    c = get();
                                    if (c <= '\n')
                                    {
                                        return c;
                                    }
                                }
                            }
                        case '*':
                            {
                                get();
                                for (; ; )
                                {
                                    switch (get())
                                    {
                                        case '*':
                                            {
                                                if (peek() == '/')
                                                {
                                                    get();
                                                    return ' ';
                                                }
                                                break;
                                            }
                                        case EOF:
                                            {
                                                throw new Exception("Error: JSMIN Unterminated comment.\n");
                                            }
                                    }
                                }
                            }
                        default:
                            {
                                return c;
                            }
                    }
                }
                return c;
            }
            /* peek -- get the next character without getting it. 
            */
            int peek()
            {
                theLookahead = get();
                return theLookahead;
            }
            /* get -- return the next character from stdin. Watch out for lookahead. If 
                    the character is a control character, translate it to a space or 
                    linefeed. 
            */
            int get()
            {
                int c = theLookahead;
                theLookahead = EOF;
                if (c == EOF)
                {
                    c = sr.Read();
                }
                if (c >= ' ' || c == '\n' || c == EOF)
                {
                    return c;
                }
                if (c == '\r')
                {
                    return '\n';
                }
                return ' ';
            }
            void put(int c)
            {
                sw.Write((char)c);
            }
            /* isAlphanum -- return true if the character is a letter, digit, underscore, 
                    dollar sign, or non-ASCII character. 
            */
            bool isAlphanum(int c)
            {
                return ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') ||
                    (c >= 'A' && c <= 'Z') || c == '_' || c == '$' || c == '\\' ||
                    c > 126);
            }
        }

        #endregion
    }
}
