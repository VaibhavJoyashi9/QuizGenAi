from flask import Flask, request, jsonify
import random
from flask_cors import CORS
import re
import string
import nltk
import spacy
from nltk.corpus import stopwords

nltk.download('stopwords')
stop_words = set(stopwords.words('english'))

# Load SpaCy NLP model once
nlp = spacy.load("en_core_web_sm")

app = Flask(__name__)
CORS(app)

def extract_keywords(text, num_keywords):
    doc = nlp(text)
    candidates = set()
    for token in doc:
        if token.pos_ in ['PROPN', 'NOUN'] and len(token.text) > 3 and token.text.lower() not in stop_words:
            candidates.add(token.text)

    keywords = list(candidates)
    random.shuffle(keywords)
    return keywords[:num_keywords]

def generate_fake_options(correct, all_words):
    all_words_clean = list(set([
        word.strip('.,') for word in all_words
        if word.lower() not in stop_words and word.isalpha() and len(word) > 4 and word != correct
    ]))
    options = [correct]
    while len(options) < 4 and all_words_clean:
        fake = random.choice(all_words_clean)
        if fake not in options:
            options.append(fake)
    random.shuffle(options)
    return options

def generate_fill_in_the_blank(sentence, keyword, all_words):
    # Case-insensitive replacement
    pattern = re.compile(re.escape(keyword), re.IGNORECASE)
    question = pattern.sub("_____", sentence, count=1)
    options = generate_fake_options(keyword, all_words)
    return question, options, keyword

def generate_definition_type(keyword, sentence, all_words):
    question = f"Which one of the following is responsible for or refers to: \"{sentence.strip()}\"?"
    options = generate_fake_options(keyword, all_words)
    return question, options, keyword

def generate_mcqs(content, num_questions, difficulty="easy"):
    sentences = [s.strip() for s in content.split('.') if len(s.split()) > 5]
    all_words = list(set(content.split()))
    keywords = extract_keywords(content, num_questions)

    mcqs = []
    for i in range(min(num_questions, len(keywords))):
        keyword = keywords[i]
        sentence = next((s for s in sentences if keyword in s), None)
        if not sentence:
            continue

        # Difficulty-based type selection
        if difficulty == "easy":
            q_type = "definition"
        elif difficulty == "hard":
            q_type = "fill"
        else:
            q_type = random.choice(["fill", "definition"])

        if q_type == "fill":
            question, options, answer = generate_fill_in_the_blank(sentence, keyword, all_words)
        else:
            question, options, answer = generate_definition_type(keyword, sentence, all_words)

        if len(options) < 4:
            continue

        mcqs.append({
            "question": question,
            "option1": options[0],
            "option2": options[1],
            "option3": options[2],
            "option4": options[3],
            "answer": answer
        })

    return mcqs

@app.route('/generate-mcq', methods=['POST'])
def generate_mcq_api():
    data = request.get_json()
    print(data)
    content = data.get('content', '')
    num_questions = int(data.get('num_questions', 5))
    difficulty = data.get('difficulty', 'easy')

    if not content.strip():
        return jsonify({"error": "Content is empty"}), 400

    questions = generate_mcqs(content, num_questions, difficulty)
    print(questions)
    return jsonify(questions)

if __name__ == '__main__':
    app.run(port=5000)
